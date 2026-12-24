using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJobDiscoveryTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BoardTokenOrFeedUrl",
                table: "JobSources",
                type: "varchar(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSyncedAtUtc",
                table: "JobSources",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderKey",
                table: "JobSources",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalJobId",
                table: "JobPostings",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSeenAtUtc",
                table: "JobPostings",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobPostings_ExternalJobId",
                table: "JobPostings",
                column: "ExternalJobId");

            migrationBuilder.CreateIndex(
                name: "IX_JobPostings_JobSourceId_ExternalJobId",
                table: "JobPostings",
                columns: new[] { "JobSourceId", "ExternalJobId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_JobPostings_ExternalJobId",
                table: "JobPostings");

            migrationBuilder.DropIndex(
                name: "IX_JobPostings_JobSourceId_ExternalJobId",
                table: "JobPostings");

            migrationBuilder.DropColumn(
                name: "BoardTokenOrFeedUrl",
                table: "JobSources");

            migrationBuilder.DropColumn(
                name: "LastSyncedAtUtc",
                table: "JobSources");

            migrationBuilder.DropColumn(
                name: "ProviderKey",
                table: "JobSources");

            migrationBuilder.DropColumn(
                name: "ExternalJobId",
                table: "JobPostings");

            migrationBuilder.DropColumn(
                name: "LastSeenAtUtc",
                table: "JobPostings");
        }
    }
}
