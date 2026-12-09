using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatrulhaBuracos.API.Migrations
{
    /// <inheritdoc />
    public partial class CoordinatesMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "Forms",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "Forms",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Forms");
        }
    }
}
