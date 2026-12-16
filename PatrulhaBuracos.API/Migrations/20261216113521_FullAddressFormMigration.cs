using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace PatrulhaBuracos.API.Migrations
{
    /// <inheritdoc />
    public partial class FullAddressFormMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "Cidade",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "Rua",
                table: "Forms");

            migrationBuilder.AddColumn<int>(
                name: "IdGeoData",
                table: "Forms",
                type: "int",
                nullable: false,
                defaultValue: 0);



            migrationBuilder.CreateTable(
                name: "Geobank",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdRua = table.Column<int>(type: "int", nullable: false),
                    IdBairro = table.Column<int>(type: "int", nullable: false),
                    IdCidade = table.Column<int>(type: "int", nullable: false),
                    IdEstado = table.Column<int>(type: "int", nullable: false),
                    Latitude = table.Column<float>(type: "float", nullable: false),
                    Longitude = table.Column<float>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Geobank", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql(@"
                    ALTER TABLE `patrburaapi`.`geobank`
                    ADD CONSTRAINT `FK_Geobank_OSM_sudeste_lines_IdRua`
                    FOREIGN KEY (`IdRua`)
                    REFERENCES `OSM_sudeste`.`lines` (`Id`)
                    ON DELETE CASCADE;
                ");
            migrationBuilder.Sql(@"
                    ALTER TABLE `patrburaapi`.`geobank`
                    ADD CONSTRAINT `FK_Geobank_OSM_sudeste_points_IdBairro`
                    FOREIGN KEY (`IdBairro`)
                    REFERENCES `OSM_sudeste`.`points` (`Id`)
                    ON DELETE CASCADE;
                ");
            migrationBuilder.Sql(@"
                    ALTER TABLE `patrburaapi`.`geobank`
                    ADD CONSTRAINT `FK_Geobank_OSM_sudeste_multipolygons_IdCidade`
                    FOREIGN KEY (`IdCidade`)
                    REFERENCES `OSM_sudeste`.`multipolygons` (`Id`)
                    ON DELETE CASCADE;
                ");
            migrationBuilder.Sql(@"
                    ALTER TABLE `patrburaapi`.`geobank`
                    ADD CONSTRAINT `FK_Geobank_OSM_sudeste_multipolygons_IdEstado`
                    FOREIGN KEY (`IdEstado`)
                    REFERENCES `OSM_sudeste`.`multipolygons` (`Id`)
                    ON DELETE CASCADE;
                ");

            migrationBuilder.CreateIndex(
                name: "IX_Forms_IdGeoData",
                table: "Forms",
                column: "IdGeoData");

            migrationBuilder.CreateIndex(
                name: "IX_Geobank_IdBairro",
                table: "Geobank",
                column: "IdBairro");

            migrationBuilder.CreateIndex(
                name: "IX_Geobank_IdCidade",
                table: "Geobank",
                column: "IdCidade");

            migrationBuilder.CreateIndex(
                name: "IX_Geobank_IdEstado",
                table: "Geobank",
                column: "IdEstado");

            migrationBuilder.CreateIndex(
                name: "IX_Geobank_IdRua",
                table: "Geobank",
                column: "IdRua");

            migrationBuilder.AddForeignKey(
                name: "FK_Forms_Geobank_IdGeoData",
                table: "Forms",
                column: "IdGeoData",
                principalTable: "Geobank",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Forms_Geobank_IdGeoData",
                table: "Forms");

            migrationBuilder.Sql(@"
                ALTER TABLE `patrburaapi`.`geobank`
                DROP FOREIGN KEY `FK_Geobank_OSM_sudeste_lines_IdRua`;
            ");
            migrationBuilder.Sql(@"
                ALTER TABLE `patrburaapi`.`geobank`
                DROP FOREIGN KEY `FK_Geobank_OSM_sudeste_points_IdBairro`;
            ");
            migrationBuilder.Sql(@"
                ALTER TABLE `patrburaapi`.`geobank`
                DROP FOREIGN KEY `FK_Geobank_OSM_sudeste_multipolygons_IdCidade`;
            ");
            migrationBuilder.Sql(@"
                ALTER TABLE `patrburaapi`.`geobank`
                DROP FOREIGN KEY `FK_Geobank_OSM_sudeste_multipolygons_IdEstado`;
            ");

            migrationBuilder.DropTable(
                name: "Geobank");

            migrationBuilder.DropTable(
                name: "Multipolygon");

            migrationBuilder.DropTable(
                name: "lines");

            migrationBuilder.DropTable(
                name: "points");

            migrationBuilder.DropIndex(
                name: "IX_Forms_IdGeoData",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "IdGeoData",
                table: "Forms");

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

            migrationBuilder.AddColumn<string>(
                name: "Rua",
                table: "Forms",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
