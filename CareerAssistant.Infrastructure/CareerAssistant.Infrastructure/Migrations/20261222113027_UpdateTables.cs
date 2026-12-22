using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobRecommendation_Resumes_ResumeId",
                table: "JobRecommendation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobRecommendation",
                table: "JobRecommendation");

            migrationBuilder.RenameTable(
                name: "JobRecommendation",
                newName: "JobRecommendations");

            migrationBuilder.RenameIndex(
                name: "IX_JobRecommendation_ResumeId",
                table: "JobRecommendations",
                newName: "IX_JobRecommendations_ResumeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobRecommendations",
                table: "JobRecommendations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JobRecommendations_Resumes_ResumeId",
                table: "JobRecommendations",
                column: "ResumeId",
                principalTable: "Resumes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobRecommendations_Resumes_ResumeId",
                table: "JobRecommendations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JobRecommendations",
                table: "JobRecommendations");

            migrationBuilder.RenameTable(
                name: "JobRecommendations",
                newName: "JobRecommendation");

            migrationBuilder.RenameIndex(
                name: "IX_JobRecommendations_ResumeId",
                table: "JobRecommendation",
                newName: "IX_JobRecommendation_ResumeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_JobRecommendation",
                table: "JobRecommendation",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_JobRecommendation_Resumes_ResumeId",
                table: "JobRecommendation",
                column: "ResumeId",
                principalTable: "Resumes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
