using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaCondominios.Migrations
{
    /// <inheritdoc />
    public partial class PruebaCondominiosDoHa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DomicilioHabitantes",
                columns: table => new
                {
                    IdDomicilioHabitante = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdDomicilio = table.Column<int>(type: "int", nullable: false),
                    IdHabitante = table.Column<int>(type: "int", nullable: false),
                    EsTitular = table.Column<bool>(type: "bit", nullable: false),
                    TotalHabitantes = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstadoOcupacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DomicilioHabitantes", x => x.IdDomicilioHabitante);
                    table.ForeignKey(
                        name: "FK_DomicilioHabitantes_Domicilios_IdDomicilio",
                        column: x => x.IdDomicilio,
                        principalTable: "Domicilios",
                        principalColumn: "IdDomicilio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DomicilioHabitantes_Habitantes_IdHabitante",
                        column: x => x.IdHabitante,
                        principalTable: "Habitantes",
                        principalColumn: "IdHabitante",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DomicilioHabitantes_IdDomicilio",
                table: "DomicilioHabitantes",
                column: "IdDomicilio");

            migrationBuilder.CreateIndex(
                name: "IX_DomicilioHabitantes_IdHabitante",
                table: "DomicilioHabitantes",
                column: "IdHabitante");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DomicilioHabitantes");
        }
    }
}
