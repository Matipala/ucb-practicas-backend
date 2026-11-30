using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UCB.Practicas.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCareerConfigurationDraftIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_career_configurations_active",
                schema: "career_config",
                table: "career_configurations");

            migrationBuilder.CreateIndex(
                name: "ux_career_configurations_draft",
                schema: "career_config",
                table: "career_configurations",
                columns: new[] { "career_id", "academic_period_id" },
                unique: true,
                filter: "status = 'Draft'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_career_configurations_draft",
                schema: "career_config",
                table: "career_configurations");

            migrationBuilder.CreateIndex(
                name: "ux_career_configurations_active",
                schema: "career_config",
                table: "career_configurations",
                columns: new[] { "career_id", "academic_period_id" },
                unique: true,
                filter: "status = 'Active'");
        }
    }
}
