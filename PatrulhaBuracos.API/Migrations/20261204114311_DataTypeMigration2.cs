using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatrulhaBuracos.API.Migrations
{
    /// <inheritdoc />
    public partial class DataTypeMigration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "NumContato",
                table: "Forms",
                type: "int(13)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int(12)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "NumContato",
                table: "Forms",
                type: "int(12)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int(13)");
        }
    }
}
