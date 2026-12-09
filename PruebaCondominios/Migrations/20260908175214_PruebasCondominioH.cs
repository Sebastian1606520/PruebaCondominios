using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaCondominios.Migrations
{
    /// <inheritdoc />
    public partial class PruebasCondominioH : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TiposHabitante",
                columns: table => new
                {
                    IdTipoHabitante = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposHabitante", x => x.IdTipoHabitante);
                });

            migrationBuilder.CreateTable(
                name: "Habitantes",
                columns: table => new
                {
                    IdHabitante = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cedula = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nombres = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EsTitularContrato = table.Column<bool>(type: "bit", nullable: false),
                    IdTipoHabitante = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habitantes", x => x.IdHabitante);
                    table.ForeignKey(
                        name: "FK_Habitantes_TiposHabitante_IdTipoHabitante",
                        column: x => x.IdTipoHabitante,
                        principalTable: "TiposHabitante",
                        principalColumn: "IdTipoHabitante",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Habitantes_IdTipoHabitante",
                table: "Habitantes",
                column: "IdTipoHabitante");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Habitantes");

            migrationBuilder.DropTable(
                name: "TiposHabitante");
        }
    }
}
