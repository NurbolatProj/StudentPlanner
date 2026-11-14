using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentPlanner.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFocusSessionRecoveryAndHistoryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FocusSessions_OwnerId_StartTime",
                table: "FocusSessions");

            migrationBuilder.AddColumn<string>(
                name: "AppInstanceId",
                table: "FocusSessions",
                type: "TEXT",
                maxLength: 36,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "StartTimeUtcTicks",
                table: "FocusSessions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.Sql("UPDATE FocusSessions SET StartTimeUtcTicks = CAST((julianday(StartTime) - 1721425.5) * 864000000000 AS INTEGER);");
            migrationBuilder.Sql("UPDATE FocusSessions SET EndTime = strftime('%Y-%m-%dT%H:%M:%f+00:00','now'), Status = 2 WHERE EndTime IS NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_FocusSessions_OwnerId_StartTimeUtcTicks",
                table: "FocusSessions",
                columns: new[] { "OwnerId", "StartTimeUtcTicks" });

            migrationBuilder.CreateIndex(
                name: "IX_FocusSessions_OwnerId",
                table: "FocusSessions",
                column: "OwnerId",
                unique: true,
                filter: "\"EndTime\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FocusSessions_OwnerId_StartTimeUtcTicks",
                table: "FocusSessions");

            migrationBuilder.DropIndex(
                name: "IX_FocusSessions_OwnerId",
                table: "FocusSessions");

            migrationBuilder.DropColumn(
                name: "AppInstanceId",
                table: "FocusSessions");

            migrationBuilder.DropColumn(
                name: "StartTimeUtcTicks",
                table: "FocusSessions");

            migrationBuilder.CreateIndex(
                name: "IX_FocusSessions_OwnerId_StartTime",
                table: "FocusSessions",
                columns: new[] { "OwnerId", "StartTime" });
        }
    }
}
