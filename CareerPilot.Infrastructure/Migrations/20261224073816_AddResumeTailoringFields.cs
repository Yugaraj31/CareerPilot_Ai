using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddResumeTailoringFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ChangesExplanation",
                table: "ResumeVersions",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CoverLetterText",
                table: "ResumeVersions",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HighlightedKeywordsJson",
                table: "ResumeVersions",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<Guid>(
                name: "JobPostingId",
                table: "ResumeVersions",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "UsedAI",
                table: "ResumeVersions",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ResumeVersions_JobPostingId",
                table: "ResumeVersions",
                column: "JobPostingId");

            migrationBuilder.AddForeignKey(
                name: "FK_ResumeVersions_JobPostings_JobPostingId",
                table: "ResumeVersions",
                column: "JobPostingId",
                principalTable: "JobPostings",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResumeVersions_JobPostings_JobPostingId",
                table: "ResumeVersions");

            migrationBuilder.DropIndex(
                name: "IX_ResumeVersions_JobPostingId",
                table: "ResumeVersions");

            migrationBuilder.DropColumn(
                name: "ChangesExplanation",
                table: "ResumeVersions");

            migrationBuilder.DropColumn(
                name: "CoverLetterText",
                table: "ResumeVersions");

            migrationBuilder.DropColumn(
                name: "HighlightedKeywordsJson",
                table: "ResumeVersions");

            migrationBuilder.DropColumn(
                name: "JobPostingId",
                table: "ResumeVersions");

            migrationBuilder.DropColumn(
                name: "UsedAI",
                table: "ResumeVersions");
        }
    }
}
