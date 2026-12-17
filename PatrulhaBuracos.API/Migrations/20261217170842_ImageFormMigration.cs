using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatrulhaBuracos.API.Migrations
{
    /// <inheritdoc />
    public partial class ImageFormMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Arquivo",
                table: "Forms");

            migrationBuilder.AddColumn<Guid>(
                name: "IdImage",
                table: "Geobank",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    StorageKey = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContentType = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Geobank_IdImage",
                table: "Geobank",
                column: "IdImage");

            migrationBuilder.AddForeignKey(
                name: "FK_Geobank_Images_IdImage",
                table: "Geobank",
                column: "IdImage",
                principalTable: "Images",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Geobank_Images_IdImage",
                table: "Geobank");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropIndex(
                name: "IX_Geobank_IdImage",
                table: "Geobank");

            migrationBuilder.DropColumn(
                name: "IdImage",
                table: "Geobank");

            migrationBuilder.AddColumn<string>(
                name: "Arquivo",
                table: "Forms",
                type: "varchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
