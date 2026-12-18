using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatrulhaBuracos.API.Migrations
{
    /// <inheritdoc />
    public partial class FormIdGeodataMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdForm",
                table: "Geobank",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Geobank_IdForm",
                table: "Geobank",
                column: "IdForm");

            migrationBuilder.AddForeignKey(
                name: "FK_Geobank_Forms_IdForm",
                table: "Geobank",
                column: "IdForm",
                principalTable: "Forms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Geobank_Forms_IdForm",
                table: "Geobank");

            migrationBuilder.DropIndex(
                name: "IX_Geobank_IdForm",
                table: "Geobank");

            migrationBuilder.DropColumn(
                name: "IdForm",
                table: "Geobank");
        }
    }
}
