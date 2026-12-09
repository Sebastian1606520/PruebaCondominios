using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaCondominios.Migrations
{
    /// <inheritdoc />
    public partial class PruebaCondominiosFP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FormaPago",
                table: "PagosCuotas");

            migrationBuilder.AddColumn<int>(
                name: "IdFormaPago",
                table: "PagosCuotas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "FormasPago",
                columns: table => new
                {
                    IdFormaPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormasPago", x => x.IdFormaPago);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PagosCuotas_IdFormaPago",
                table: "PagosCuotas",
                column: "IdFormaPago");

            migrationBuilder.AddForeignKey(
                name: "FK_PagosCuotas_FormasPago_IdFormaPago",
                table: "PagosCuotas",
                column: "IdFormaPago",
                principalTable: "FormasPago",
                principalColumn: "IdFormaPago",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PagosCuotas_FormasPago_IdFormaPago",
                table: "PagosCuotas");

            migrationBuilder.DropTable(
                name: "FormasPago");

            migrationBuilder.DropIndex(
                name: "IX_PagosCuotas_IdFormaPago",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "IdFormaPago",
                table: "PagosCuotas");

            migrationBuilder.AddColumn<string>(
                name: "FormaPago",
                table: "PagosCuotas",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }
    }
}
