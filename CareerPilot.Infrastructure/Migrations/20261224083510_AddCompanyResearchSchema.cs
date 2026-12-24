using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyResearchSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompanyResearch",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    CompanyId = table.Column<Guid>(type: "char(36)", nullable: false),
                    Overview = table.Column<string>(type: "longtext", nullable: true),
                    Industry = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    ProductsAndServices = table.Column<string>(type: "longtext", nullable: true),
                    EngineeringTechStack = table.Column<string>(type: "longtext", nullable: true),
                    InterviewProcessSummary = table.Column<string>(type: "longtext", nullable: true),
                    RelevantJobRequirementsSummary = table.Column<string>(type: "longtext", nullable: true),
                    CompletenessPercent = table.Column<int>(type: "int", nullable: false),
                    UsedAI = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LastResearchedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyResearch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyResearch_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ResearchSources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    CompanyResearchId = table.Column<Guid>(type: "char(36)", nullable: false),
                    SourceName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    SourceUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    SourceType = table.Column<int>(type: "int", nullable: false),
                    ConfidenceLevel = table.Column<int>(type: "int", nullable: false),
                    PublishedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CollectedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Summary = table.Column<string>(type: "varchar(3000)", maxLength: 3000, nullable: false),
                    RawExcerpt = table.Column<string>(type: "longtext", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearchSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResearchSources_CompanyResearch_CompanyResearchId",
                        column: x => x.CompanyResearchId,
                        principalTable: "CompanyResearch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyResearch_CompanyId",
                table: "CompanyResearch",
                column: "CompanyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResearchSources_CompanyResearchId",
                table: "ResearchSources",
                column: "CompanyResearchId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResearchSources");

            migrationBuilder.DropTable(
                name: "CompanyResearch");
        }
    }
}
