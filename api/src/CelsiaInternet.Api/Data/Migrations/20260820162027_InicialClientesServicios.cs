using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CelsiaInternet.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InicialClientesServicios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    identificacion = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    nombres = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    apellidos = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    tipoIdentificacion = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    fechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    numeroCelular = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    correoElectronico = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.identificacion);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "servicios",
                columns: table => new
                {
                    identificacion = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    servicio = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    fechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    ultimaFacturacion = table.Column<DateOnly>(type: "date", nullable: false),
                    ultimoPago = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_servicios", x => new { x.identificacion, x.servicio });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // Se agrega la FK con SQL crudo (en vez de table.ForeignKey) porque EF Core
            // no expone una acción de referencia independiente para ON UPDATE: el modelo
            // de datos exige específicamente ON UPDATE CASCADE ON DELETE NO ACTION.
            migrationBuilder.Sql(
                "ALTER TABLE `servicios` ADD CONSTRAINT `servicios_FK1` " +
                "FOREIGN KEY (`identificacion`) REFERENCES `clientes` (`identificacion`) " +
                "ON UPDATE CASCADE ON DELETE NO ACTION;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "servicios");

            migrationBuilder.DropTable(
                name: "clientes");
        }
    }
}
