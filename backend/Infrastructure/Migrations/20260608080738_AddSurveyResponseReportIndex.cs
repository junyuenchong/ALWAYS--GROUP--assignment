using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSurveyResponseReportIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Keep IX_survey_responses_survey_id (required by FK) — only add the report composite index
            migrationBuilder.CreateIndex(
                name: "IX_survey_responses_survey_id_survey_date_outlet_id",
                table: "survey_responses",
                columns: new[] { "survey_id", "survey_date", "outlet_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_survey_responses_survey_id_survey_date_outlet_id",
                table: "survey_responses");
        }
    }
}
