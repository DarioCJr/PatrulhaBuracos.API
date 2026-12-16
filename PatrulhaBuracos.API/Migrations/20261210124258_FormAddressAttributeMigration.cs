using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatrulhaBuracos.API.Migrations
{
    /// <inheritdoc />
    public partial class FormAddressAttributeMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Endereco",
                table: "Forms",
                newName: "Rua");

            migrationBuilder.AddColumn<string>(
                name: "Bairro",
                table: "Forms",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Cidade",
                table: "Forms",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "Cidade",
                table: "Forms");

            migrationBuilder.RenameColumn(
                name: "Rua",
                table: "Forms",
                newName: "Endereco");
        }
    }
}
