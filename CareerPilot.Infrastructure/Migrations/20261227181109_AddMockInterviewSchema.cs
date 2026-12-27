using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMockInterviewSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MockInterviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    CandidateProfileId = table.Column<Guid>(type: "char(36)", nullable: false),
                    CompanyId = table.Column<Guid>(type: "char(36)", nullable: true),
                    JobPostingId = table.Column<Guid>(type: "char(36)", nullable: true),
                    InterviewType = table.Column<int>(type: "int", nullable: false),
                    Difficulty = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CurrentQuestionIndex = table.Column<int>(type: "int", nullable: false),
                    OverallScore = table.Column<int>(type: "int", nullable: true),
                    FinalFeedbackSummary = table.Column<string>(type: "longtext", nullable: true),
                    WeakTopicsJson = table.Column<string>(type: "longtext", nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MockInterviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MockInterviews_CandidateProfiles_CandidateProfileId",
                        column: x => x.CandidateProfileId,
                        principalTable: "CandidateProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MockInterviews_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MockInterviews_JobPostings_JobPostingId",
                        column: x => x.JobPostingId,
                        principalTable: "JobPostings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MockInterviewQuestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    MockInterviewId = table.Column<Guid>(type: "char(36)", nullable: false),
                    QuestionOrder = table.Column<int>(type: "int", nullable: false),
                    Topic = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    QuestionText = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false),
                    IdealAnswerReference = table.Column<string>(type: "longtext", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MockInterviewQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MockInterviewQuestions_MockInterviews_MockInterviewId",
                        column: x => x.MockInterviewId,
                        principalTable: "MockInterviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CandidateAnswers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    MockInterviewQuestionId = table.Column<Guid>(type: "char(36)", nullable: false),
                    AnswerText = table.Column<string>(type: "longtext", nullable: false),
                    SubmittedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CandidateAnswers_MockInterviewQuestions_MockInterviewQuestio~",
                        column: x => x.MockInterviewQuestionId,
                        principalTable: "MockInterviewQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InterviewEvaluations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    CandidateAnswerId = table.Column<Guid>(type: "char(36)", nullable: false),
                    TechnicalCorrectnessScore = table.Column<int>(type: "int", nullable: false),
                    UnderstandingScore = table.Column<int>(type: "int", nullable: false),
                    CommunicationScore = table.Column<int>(type: "int", nullable: false),
                    ProblemSolvingScore = table.Column<int>(type: "int", nullable: false),
                    PracticalExperienceScore = table.Column<int>(type: "int", nullable: false),
                    CompletenessScore = table.Column<int>(type: "int", nullable: false),
                    ConfidenceScore = table.Column<int>(type: "int", nullable: false),
                    OverallQuestionScore = table.Column<int>(type: "int", nullable: false),
                    StrengthsJson = table.Column<string>(type: "longtext", nullable: false),
                    WeaknessesJson = table.Column<string>(type: "longtext", nullable: false),
                    CorrectAnswerExplanation = table.Column<string>(type: "longtext", nullable: false),
                    BetterSampleAnswer = table.Column<string>(type: "longtext", nullable: false),
                    FollowUpQuestion = table.Column<string>(type: "longtext", nullable: true),
                    TopicsToReviseJson = table.Column<string>(type: "longtext", nullable: false),
                    RecommendedExercisesJson = table.Column<string>(type: "longtext", nullable: false),
                    UsedAI = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterviewEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterviewEvaluations_CandidateAnswers_CandidateAnswerId",
                        column: x => x.CandidateAnswerId,
                        principalTable: "CandidateAnswers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CandidateAnswers_MockInterviewQuestionId",
                table: "CandidateAnswers",
                column: "MockInterviewQuestionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InterviewEvaluations_CandidateAnswerId",
                table: "InterviewEvaluations",
                column: "CandidateAnswerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MockInterviewQuestions_MockInterviewId",
                table: "MockInterviewQuestions",
                column: "MockInterviewId");

            migrationBuilder.CreateIndex(
                name: "IX_MockInterviews_CandidateProfileId",
                table: "MockInterviews",
                column: "CandidateProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_MockInterviews_CompanyId",
                table: "MockInterviews",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MockInterviews_JobPostingId",
                table: "MockInterviews",
                column: "JobPostingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InterviewEvaluations");

            migrationBuilder.DropTable(
                name: "CandidateAnswers");

            migrationBuilder.DropTable(
                name: "MockInterviewQuestions");

            migrationBuilder.DropTable(
                name: "MockInterviews");
        }
    }
}
