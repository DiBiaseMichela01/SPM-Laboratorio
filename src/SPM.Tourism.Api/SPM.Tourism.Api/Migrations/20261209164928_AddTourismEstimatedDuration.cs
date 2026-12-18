using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SPM.Tourism.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTourismEstimatedDuration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EstimatedDurationMinutes",
                table: "TourismContents",
                type: "INTEGER",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstimatedDurationMinutes",
                table: "TourismContents");
        }
    }
}
