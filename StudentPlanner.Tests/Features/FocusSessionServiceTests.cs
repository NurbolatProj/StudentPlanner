using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using StudentPlanner.Data;
using StudentPlanner.Models;
using StudentPlanner.Services.Focus;
using StudentPlanner.Services.Interfaces;
using StudentPlanner.Services.Insights;
using Xunit;

namespace StudentPlanner.Tests.Features;

public sealed class FocusSessionServiceTests
{
    [Fact]
    public async Task FocusSession_PersistsMonotonicDurationPauseResumeAndIsolatesUsers()
    {
        var database = await CreateDatabaseAsync();
        try
        {
            var serviceA = CreateService(database.Factory, "user-a");
            Assert.Empty((await serviceA.GetStatisticsAsync(DateTimeOffset.Now)).RecentSessions);
            var ownAssignment = await GetAssignmentId(database.Factory, "user-a");
            var sessionId = await serviceA.StartAsync(ownAssignment, FocusSessionType.Focus, 1);
            await Task.Delay(1200);
            await serviceA.PauseAsync();
            var paused = serviceA.GetElapsedSeconds();
            await using (var checkpointDb = await database.Factory.CreateDbContextAsync())
                Assert.Equal(paused, await checkpointDb.FocusSessions.Where(s => s.Id == sessionId).Select(s => s.ActualDurationSeconds).SingleAsync());
            await Task.Delay(1100);
            Assert.Equal(paused, serviceA.GetElapsedSeconds());
            await serviceA.ResumeAsync();
            await Task.Delay(1100);
            var record = await serviceA.EndAsync(FocusSessionStatus.Completed);
            Assert.NotNull(record);
            Assert.Equal(sessionId, record!.Id);
            Assert.InRange(record.ActualDurationSeconds, 2, 4);
            Assert.Null(await serviceA.EndAsync(FocusSessionStatus.Completed));

            var statsA = await serviceA.GetStatisticsAsync(DateTimeOffset.Now);
            Assert.Equal(1, statsA.CompletedSessions);
            var insightA = await new StudyInsightsService(database.Factory, new TestUser("user-a")).GetAsync(DateTime.Today, 7);
            Assert.DoesNotContain(insightA.Plan, item => item.Title == "Assignment B");

            var serviceB = CreateService(database.Factory, "user-b");
            Assert.Empty((await serviceB.GetStatisticsAsync(DateTimeOffset.Now)).RecentSessions);
            var foreignAssignment = await GetAssignmentId(database.Factory, "user-b");
            await Assert.ThrowsAsync<System.ComponentModel.DataAnnotations.ValidationException>(() =>
                serviceA.StartAsync(foreignAssignment, FocusSessionType.Focus, 25));

            await serviceA.DisposeAsync();
            await serviceB.DisposeAsync();
        }
        finally { DeleteDatabase(database.Path); }
    }

    [Fact]
    public async Task FocusHistory_IsBoundedOrderedStableAndUserScoped()
    {
        var database = await CreateDatabaseAsync();
        try
        {
            var now = DateTimeOffset.UtcNow;
            await using (var db = await database.Factory.CreateDbContextAsync())
            {
                for (var i = 0; i < 30; i++)
                {
                    var time = i < 3 ? now : now.AddMinutes(-i);
                    db.FocusSessions.Add(new FocusSession
                    {
                        OwnerId = "user-a", StartTime = time, StartTimeUtcTicks = time.UtcDateTime.Ticks,
                        EndTime = time.AddMinutes(1), ActualDurationSeconds = 60,
                        Status = FocusSessionStatus.Completed, Type = FocusSessionType.Focus, AppInstanceId = "test"
                    });
                }
                db.FocusSessions.Add(new FocusSession
                {
                    OwnerId = "user-b", StartTime = now, StartTimeUtcTicks = now.UtcDateTime.Ticks,
                    EndTime = now.AddMinutes(1), ActualDurationSeconds = 600,
                    Status = FocusSessionStatus.Completed, Type = FocusSessionType.Focus, AppInstanceId = "test"
                });
                await db.SaveChangesAsync();
            }

            var stats = await CreateService(database.Factory, "user-a").GetStatisticsAsync(now);
            Assert.Equal(30, stats.CompletedSessions);
            Assert.Equal(1800, stats.TodaySeconds);
            Assert.Equal(8, stats.RecentSessions.Count);
            Assert.Equal(stats.RecentSessions.OrderByDescending(s => s.StartTime).ThenByDescending(s => s.Id).Select(s => s.Id),
                stats.RecentSessions.Select(s => s.Id));
            Assert.DoesNotContain(stats.RecentSessions, s => s.ActualDurationSeconds == 600);

            var userB = await CreateService(database.Factory, "user-b").GetStatisticsAsync(now);
            Assert.Equal(1, userB.CompletedSessions);
            Assert.Equal(600, userB.TodaySeconds);
            Assert.Single(userB.RecentSessions);
        }
        finally { DeleteDatabase(database.Path); }
    }

    [Fact]
    public async Task IncompleteSession_IsRecoveredAsInterruptedAndKeepsCheckpoint()
    {
        var database = await CreateDatabaseAsync();
        try
        {
            var start = DateTimeOffset.UtcNow.AddMinutes(-3);
            int sessionId;
            await using (var db = await database.Factory.CreateDbContextAsync())
            {
                var session = new FocusSession
                {
                    OwnerId = "user-a", StartTime = start, StartTimeUtcTicks = start.UtcDateTime.Ticks,
                    ActualDurationSeconds = 95, Status = FocusSessionStatus.Interrupted,
                    Type = FocusSessionType.Focus, AppInstanceId = "prior-process"
                };
                db.FocusSessions.Add(session);
                await db.SaveChangesAsync();
                sessionId = session.Id;
            }

            var stats = await CreateService(database.Factory, "user-a").GetStatisticsAsync(DateTimeOffset.UtcNow);
            var recovered = Assert.Single(stats.RecentSessions);
            Assert.Equal(sessionId, recovered.Id);
            Assert.Equal(FocusSessionStatus.Interrupted, recovered.Status);
            Assert.Equal(95, recovered.ActualDurationSeconds);
            Assert.NotNull(recovered.EndTime);
            Assert.Equal(0, stats.CompletedSessions);
        }
        finally { DeleteDatabase(database.Path); }
    }

    [Fact]
    public async Task ServiceDisposal_FinalizesOnceAndAllowsNewSession()
    {
        var database = await CreateDatabaseAsync();
        try
        {
            var service = CreateService(database.Factory, "user-a");
            var id = await service.StartAsync(null, FocusSessionType.Focus, 5);
            await Task.Delay(1100);
            await service.CheckpointAsync();
            await service.DisposeAsync();
            await service.DisposeAsync();

            await using var db = await database.Factory.CreateDbContextAsync();
            var stored = await db.FocusSessions.SingleAsync(s => s.Id == id);
            Assert.Equal(FocusSessionStatus.Interrupted, stored.Status);
            Assert.NotNull(stored.EndTime);
            Assert.InRange(stored.ActualDurationSeconds, 1, 5);

            var stopService = CreateService(database.Factory, "user-a");
            var stoppedId = await stopService.StartAsync(null, FocusSessionType.Focus, 5);
            var stopped = await stopService.EndAsync(FocusSessionStatus.Stopped);
            Assert.Equal(stoppedId, stopped!.Id);
            Assert.Equal(FocusSessionStatus.Stopped, stopped.Status);
            Assert.Null(await stopService.EndAsync(FocusSessionStatus.Stopped));
            await stopService.DisposeAsync();
        }
        finally { DeleteDatabase(database.Path); }
    }

    [Fact]
    public async Task MultipleCircuits_CannotStartDuplicateActiveSessionsForOneOwner()
    {
        var database = await CreateDatabaseAsync();
        try
        {
            var firstCircuit = CreateService(database.Factory, "user-a");
            var secondCircuit = CreateService(database.Factory, "user-a");
            var firstId = await firstCircuit.StartAsync(null, FocusSessionType.Focus, 5);
            await Assert.ThrowsAsync<InvalidOperationException>(() => secondCircuit.StartAsync(null, FocusSessionType.Focus, 5));
            await firstCircuit.EndAsync(FocusSessionStatus.Stopped);

            var nextId = await secondCircuit.StartAsync(null, FocusSessionType.Focus, 5);
            Assert.NotEqual(firstId, nextId);
            await secondCircuit.EndAsync(FocusSessionStatus.Stopped);
            await firstCircuit.DisposeAsync();
            await secondCircuit.DisposeAsync();
        }
        finally { DeleteDatabase(database.Path); }
    }

    private static FocusSessionService CreateService(TestFactory factory, string id) =>
        new(factory, new TestUser(id), NullLogger<FocusSessionService>.Instance);

    private static async Task<TestDatabase> CreateDatabaseAsync()
    {
        var path = Path.Combine(Path.GetTempPath(), $"planner-focus-{Guid.NewGuid():N}.db");
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={path};Pooling=False").Options;
        var factory = new TestFactory(options);
        await using var db = await factory.CreateDbContextAsync();
        await db.Database.EnsureCreatedAsync();
        db.Users.AddRange(User("user-a"), User("user-b"));
        db.Courses.AddRange(
            new Course { OwnerId = "user-a", Name = "Course A", Code = "CAA", Instructor = "Faculty" },
            new Course { OwnerId = "user-b", Name = "Course B", Code = "CBB", Instructor = "Faculty" });
        await db.SaveChangesAsync();
        db.Assignments.AddRange(
            new Assignment { OwnerId = "user-a", CourseId = db.Courses.Single(c => c.OwnerId == "user-a").Id, Title = "Assignment A", DueDate = DateTime.Today.AddDays(2) },
            new Assignment { OwnerId = "user-b", CourseId = db.Courses.Single(c => c.OwnerId == "user-b").Id, Title = "Assignment B", DueDate = DateTime.Today.AddDays(2) });
        await db.SaveChangesAsync();
        return new(path, factory);
    }

    private static ApplicationUser User(string id) => new()
    {
        Id = id, UserName = $"{id}@example.test", Email = $"{id}@example.test",
        NormalizedUserName = $"{id}@EXAMPLE.TEST", NormalizedEmail = $"{id}@EXAMPLE.TEST", FullName = "Test User"
    };

    private static async Task<int> GetAssignmentId(TestFactory factory, string owner)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Assignments.Where(a => a.OwnerId == owner).Select(a => a.Id).SingleAsync();
    }

    private static void DeleteDatabase(string path) { if (File.Exists(path)) File.Delete(path); }
    private sealed record TestDatabase(string Path, TestFactory Factory);
    private sealed class TestUser(string id) : ICurrentUserService
    {
        public Task<string> GetRequiredUserIdAsync(CancellationToken cancellationToken = default) => Task.FromResult(id);
    }
    private sealed class TestFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) => Task.FromResult(new AppDbContext(options));
    }
}
