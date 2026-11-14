using Microsoft.EntityFrameworkCore;
using StudentPlanner.Data;
using StudentPlanner.Models;
using StudentPlanner.Services.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace StudentPlanner.Services.Focus;

public sealed class FocusSessionService(
    IDbContextFactory<AppDbContext> factory,
    ICurrentUserService currentUser,
    ILogger<FocusSessionService> logger) : IFocusSessionService, IAsyncDisposable
{
    private const int RecentSessionLimit = 8;
    private static readonly string AppInstanceId = Guid.NewGuid().ToString("N");
    private readonly object stateGate = new();
    private readonly SemaphoreSlim lifecycleGate = new(1, 1);
    private SessionClock? active;
    private bool disposed;

    public async Task<int> StartAsync(int? assignmentId, FocusSessionType type, int targetMinutes, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(type) || targetMinutes is < 1 or > 240)
            throw new ValidationException("Choose a valid session type and duration (1–240 minutes).");

        await lifecycleGate.WaitAsync(cancellationToken);
        try
        {
            ThrowIfDisposed();
            if (GetActive() is not null) throw new InvalidOperationException("A focus session is already active.");
            var owner = await currentUser.GetRequiredUserIdAsync(cancellationToken);
            await using var db = await factory.CreateDbContextAsync(cancellationToken);
            await FinalizeSessionsFromPreviousProcessAsync(db, owner, cancellationToken);
            if (await db.FocusSessions.AsNoTracking().AnyAsync(s => s.OwnerId == owner && s.EndTime == null, cancellationToken))
                throw new InvalidOperationException("A focus session is already active for this account.");
            if (assignmentId is int assignmentKey && !await db.Assignments.AsNoTracking()
                    .AnyAsync(a => a.Id == assignmentKey && a.OwnerId == owner, cancellationToken))
                throw new ValidationException("That assignment is unavailable.");

            var startedAt = DateTimeOffset.UtcNow;
            var entity = new FocusSession
            {
                OwnerId = owner,
                AssignmentId = assignmentId,
                Type = type,
                StartTime = startedAt,
                StartTimeUtcTicks = startedAt.UtcDateTime.Ticks,
                AppInstanceId = AppInstanceId
            };
            db.FocusSessions.Add(entity);
            try { await db.SaveChangesAsync(cancellationToken); }
            catch (DbUpdateException)
            {
                if (await db.FocusSessions.AsNoTracking().AnyAsync(s => s.OwnerId == owner && s.EndTime == null, cancellationToken))
                    throw new InvalidOperationException("A focus session is already active for this account.");
                throw;
            }
            SetActive(new SessionClock(entity.Id, owner, assignmentId, targetMinutes * 60));
            return entity.Id;
        }
        finally { lifecycleGate.Release(); }
    }

    public int GetElapsedSeconds() { lock (stateGate) return active?.ElapsedSeconds ?? 0; }

    public async Task PauseAsync(CancellationToken cancellationToken = default)
    {
        var clock = GetActive() ?? throw new InvalidOperationException("No active session.");
        clock.Pause();
        await PersistElapsedAsync(clock, cancellationToken);
    }

    public Task ResumeAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();
        var clock = GetActive() ?? throw new InvalidOperationException("No active session.");
        clock.Resume();
        return Task.CompletedTask;
    }

    public async Task CheckpointAsync(CancellationToken cancellationToken = default)
    {
        var clock = GetActive();
        if (clock is not null) await PersistElapsedAsync(clock, cancellationToken);
    }

    public async Task<FocusSessionSummary?> EndAsync(FocusSessionStatus status, CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status)) throw new ValidationException("Invalid completion status.");
        await lifecycleGate.WaitAsync(cancellationToken);
        try
        {
            var clock = GetActive();
            if (clock is null) return null;
            clock.Pause();
            var seconds = clock.ElapsedSeconds;
            var ended = DateTimeOffset.UtcNow;
            await using var db = await factory.CreateDbContextAsync(cancellationToken);
            var entity = await db.FocusSessions.SingleOrDefaultAsync(s => s.Id == clock.Id && s.OwnerId == clock.OwnerId, cancellationToken);
            if (entity is null || entity.EndTime is not null)
            {
                ClearActive(clock);
                return null;
            }

            var assignment = clock.AssignmentId is int assignmentId
                ? await db.Assignments.AsNoTracking().Where(a => a.Id == assignmentId && a.OwnerId == clock.OwnerId)
                    .Select(a => new { a.Title, Code = a.Course!.Code }).SingleOrDefaultAsync(cancellationToken)
                : null;
            entity.EndTime = ended;
            entity.ActualDurationSeconds = seconds;
            entity.Status = status;
            await db.SaveChangesAsync(cancellationToken);
            ClearActive(clock);
            return new(entity.Id, entity.AssignmentId, assignment?.Title ?? "Independent study", assignment?.Code ?? "—",
                entity.StartTime, entity.EndTime, seconds, entity.Type, entity.Status);
        }
        finally { lifecycleGate.Release(); }
    }

    public async Task<FocusStatistics> GetStatisticsAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var owner = await currentUser.GetRequiredUserIdAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await FinalizeSessionsFromPreviousProcessAsync(db, owner, cancellationToken);

        var today = new DateTimeOffset(now.Date, now.Offset);
        var weekStart = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var todayTicks = today.UtcDateTime.Ticks;
        var weekTicks = weekStart.UtcDateTime.Ticks;
        var focusSessions = db.FocusSessions.AsNoTracking()
            .Where(s => s.OwnerId == owner && s.EndTime != null && s.Type == FocusSessionType.Focus);

        var todaySeconds = await focusSessions.Where(s => s.StartTimeUtcTicks >= todayTicks)
            .SumAsync(s => s.ActualDurationSeconds, cancellationToken);
        var weekSeconds = await focusSessions.Where(s => s.StartTimeUtcTicks >= weekTicks)
            .SumAsync(s => s.ActualDurationSeconds, cancellationToken);
        var completed = focusSessions.Where(s => s.Status == FocusSessionStatus.Completed);
        var completedCount = await completed.CountAsync(cancellationToken);
        var average = completedCount == 0 ? 0 : (int)Math.Round(await completed.AverageAsync(s => (double)s.ActualDurationSeconds, cancellationToken));
        var recent = await focusSessions
            .Include(s => s.Assignment).ThenInclude(a => a!.Course)
            .OrderByDescending(s => s.StartTimeUtcTicks).ThenByDescending(s => s.Id)
            .Take(RecentSessionLimit)
            .Select(s => new FocusSessionSummary(s.Id, s.AssignmentId, s.Assignment != null ? s.Assignment.Title : "Independent study",
                s.Assignment != null && s.Assignment.Course != null ? s.Assignment.Course.Code : "—",
                s.StartTime, s.EndTime, s.ActualDurationSeconds, s.Type, s.Status))
            .ToListAsync(cancellationToken);

        return new(todaySeconds, weekSeconds, completedCount, average, recent);
    }

    private async Task PersistElapsedAsync(SessionClock clock, CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var entity = await db.FocusSessions.SingleOrDefaultAsync(s => s.Id == clock.Id && s.OwnerId == clock.OwnerId, cancellationToken);
        if (entity is null || entity.EndTime is not null) return;
        entity.ActualDurationSeconds = clock.ElapsedSeconds;
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task FinalizeSessionsFromPreviousProcessAsync(AppDbContext db, string owner, CancellationToken cancellationToken)
    {
        var abandoned = await db.FocusSessions.Where(s => s.OwnerId == owner && s.EndTime == null && s.AppInstanceId != AppInstanceId)
            .ToListAsync(cancellationToken);
        if (abandoned.Count == 0) return;
        var endedAt = DateTimeOffset.UtcNow;
        foreach (var session in abandoned)
        {
            session.EndTime = endedAt;
            session.Status = FocusSessionStatus.Interrupted;
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    private SessionClock? GetActive() { lock (stateGate) return active; }
    private void SetActive(SessionClock clock) { lock (stateGate) active = clock; }
    private void ClearActive(SessionClock clock) { lock (stateGate) if (ReferenceEquals(active, clock)) active = null; }
    private void ThrowIfDisposed() { if (disposed) throw new ObjectDisposedException(nameof(FocusSessionService)); }

    public async ValueTask DisposeAsync()
    {
        if (disposed) return;
        disposed = true;
        try { await EndAsync(FocusSessionStatus.Interrupted); }
        catch (Exception ex) { logger.LogError(ex, "Active focus session could not be finalized during service disposal; it will be recovered on the next process start."); }
        lifecycleGate.Dispose();
    }

    private sealed class SessionClock(int id, string ownerId, int? assignmentId, int targetSeconds)
    {
        private long segmentStart = Stopwatch.GetTimestamp();
        private long accruedTicks;
        private bool paused;
        public int Id { get; } = id;
        public string OwnerId { get; } = ownerId;
        public int? AssignmentId { get; } = assignmentId;
        public int ElapsedSeconds
        {
            get
            {
                var ticks = accruedTicks + (paused ? 0 : Stopwatch.GetTimestamp() - segmentStart);
                return Math.Clamp((int)(ticks / (double)Stopwatch.Frequency), 0, targetSeconds);
            }
        }
        public void Pause()
        {
            if (paused) return;
            accruedTicks += Stopwatch.GetTimestamp() - segmentStart;
            paused = true;
        }
        public void Resume()
        {
            if (!paused) return;
            segmentStart = Stopwatch.GetTimestamp();
            paused = false;
        }
    }
}
