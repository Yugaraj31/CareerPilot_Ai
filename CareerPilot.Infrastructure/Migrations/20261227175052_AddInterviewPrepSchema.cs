using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInterviewPrepSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InterviewQuestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    CandidateProfileId = table.Column<Guid>(type: "char(36)", nullable: false),
                    JobPostingId = table.Column<Guid>(type: "char(36)", nullable: true),
                    CompanyId = table.Column<Guid>(type: "char(36)", nullable: true),
                    Topic = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Difficulty = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false),
                    ExpectedAnswer = table.Column<string>(type: "longtext", nullable: false),
                    Explanation = table.Column<string>(type: "longtext", nullable: false),
                    Example = table.Column<string>(type: "longtext", nullable: true),
                    FollowUpQuestionsJson = table.Column<string>(type: "longtext", nullable: false),
                    SourceClassification = table.Column<int>(type: "int", nullable: false),
                    IsPracticed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    UserNotes = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterviewQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterviewQuestions_CandidateProfiles_CandidateProfileId",
                        column: x => x.CandidateProfileId,
                        principalTable: "CandidateProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InterviewQuestions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_InterviewQuestions_JobPostings_JobPostingId",
                        column: x => x.JobPostingId,
                        principalTable: "JobPostings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "QuestionSources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    InterviewQuestionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    SourceName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    SourceUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    SourceClassification = table.Column<int>(type: "int", nullable: false),
                    ReportedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionSources_InterviewQuestions_InterviewQuestionId",
                        column: x => x.InterviewQuestionId,
                        principalTable: "InterviewQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewQuestions_CandidateProfileId_JobPostingId",
                table: "InterviewQuestions",
                columns: new[] { "CandidateProfileId", "JobPostingId" });

            migrationBuilder.CreateIndex(
                name: "IX_InterviewQuestions_CompanyId",
                table: "InterviewQuestions",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewQuestions_JobPostingId",
                table: "InterviewQuestions",
                column: "JobPostingId");

            migrationBuilder.CreateIndex(
                name: "IX_InterviewQuestions_Topic",
                table: "InterviewQuestions",
                column: "Topic");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionSources_InterviewQuestionId",
                table: "QuestionSources",
                column: "InterviewQuestionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuestionSources");

            migrationBuilder.DropTable(
                name: "InterviewQuestions");
        }
    }
}
