using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatrulhaBuracos.API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveGeodataIDFormsMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Forms_Geobank_IdGeoData",
                table: "Forms");

            migrationBuilder.DropIndex(
                name: "IX_Forms_IdGeoData",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "IdGeoData",
                table: "Forms");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdGeoData",
                table: "Forms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Forms_IdGeoData",
                table: "Forms",
                column: "IdGeoData");

            migrationBuilder.AddForeignKey(
                name: "FK_Forms_Geobank_IdGeoData",
                table: "Forms",
                column: "IdGeoData",
                principalTable: "Geobank",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
