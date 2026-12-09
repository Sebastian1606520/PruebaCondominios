using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaCondominios.Migrations
{
    /// <inheritdoc />
    public partial class PruebaCondominiosCuotas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bancos",
                columns: table => new
                {
                    IdBanco = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bancos", x => x.IdBanco);
                });

            migrationBuilder.CreateTable(
                name: "TiposAreaComun",
                columns: table => new
                {
                    IdTipoAreaComun = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposAreaComun", x => x.IdTipoAreaComun);
                });

            migrationBuilder.CreateTable(
                name: "ValoresCuota",
                columns: table => new
                {
                    IdValorCuota = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCondominio = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ValoresCuota", x => x.IdValorCuota);
                    table.ForeignKey(
                        name: "FK_ValoresCuota_Condominios_IdCondominio",
                        column: x => x.IdCondominio,
                        principalTable: "Condominios",
                        principalColumn: "IdCondominio",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CuentasBancarias",
                columns: table => new
                {
                    IdCuentaBancaria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCondominio = table.Column<int>(type: "int", nullable: false),
                    IdBanco = table.Column<int>(type: "int", nullable: false),
                    NumeroCuenta = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TipoCuenta = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TitularCuenta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuentasBancarias", x => x.IdCuentaBancaria);
                    table.ForeignKey(
                        name: "FK_CuentasBancarias_Bancos_IdBanco",
                        column: x => x.IdBanco,
                        principalTable: "Bancos",
                        principalColumn: "IdBanco",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuentasBancarias_Condominios_IdCondominio",
                        column: x => x.IdCondominio,
                        principalTable: "Condominios",
                        principalColumn: "IdCondominio",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AreasComunes",
                columns: table => new
                {
                    IdAreaComun = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCondominio = table.Column<int>(type: "int", nullable: false),
                    IdTipoAreaComun = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Tamaño = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    PrecioHora = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AreasComunes", x => x.IdAreaComun);
                    table.ForeignKey(
                        name: "FK_AreasComunes_Condominios_IdCondominio",
                        column: x => x.IdCondominio,
                        principalTable: "Condominios",
                        principalColumn: "IdCondominio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AreasComunes_TiposAreaComun_IdTipoAreaComun",
                        column: x => x.IdTipoAreaComun,
                        principalTable: "TiposAreaComun",
                        principalColumn: "IdTipoAreaComun",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cuotas",
                columns: table => new
                {
                    IdCuota = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdDomicilio = table.Column<int>(type: "int", nullable: false),
                    IdValorCuota = table.Column<int>(type: "int", nullable: false),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Saldo = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    FechaGeneracion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstadoCuota = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cuotas", x => x.IdCuota);
                    table.ForeignKey(
                        name: "FK_Cuotas_Domicilios_IdDomicilio",
                        column: x => x.IdDomicilio,
                        principalTable: "Domicilios",
                        principalColumn: "IdDomicilio",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cuotas_ValoresCuota_IdValorCuota",
                        column: x => x.IdValorCuota,
                        principalTable: "ValoresCuota",
                        principalColumn: "IdValorCuota",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ArriendosAreaComun",
                columns: table => new
                {
                    IdArriendoAreaComun = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdAreaComun = table.Column<int>(type: "int", nullable: false),
                    IdDomicilioHabitante = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeSpan>(type: "time", nullable: false),
                    PrecioHora = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    EstadoArriendo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaLiberacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArriendosAreaComun", x => x.IdArriendoAreaComun);
                    table.ForeignKey(
                        name: "FK_ArriendosAreaComun_AreasComunes_IdAreaComun",
                        column: x => x.IdAreaComun,
                        principalTable: "AreasComunes",
                        principalColumn: "IdAreaComun",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArriendosAreaComun_DomicilioHabitantes_IdDomicilioHabitante",
                        column: x => x.IdDomicilioHabitante,
                        principalTable: "DomicilioHabitantes",
                        principalColumn: "IdDomicilioHabitante",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PagosCuotas",
                columns: table => new
                {
                    IdPagoCuota = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCuota = table.Column<int>(type: "int", nullable: false),
                    IdCuentaBancaria = table.Column<int>(type: "int", nullable: false),
                    ValorPagado = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FormaPago = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Observacion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagosCuotas", x => x.IdPagoCuota);
                    table.ForeignKey(
                        name: "FK_PagosCuotas_CuentasBancarias_IdCuentaBancaria",
                        column: x => x.IdCuentaBancaria,
                        principalTable: "CuentasBancarias",
                        principalColumn: "IdCuentaBancaria",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PagosCuotas_Cuotas_IdCuota",
                        column: x => x.IdCuota,
                        principalTable: "Cuotas",
                        principalColumn: "IdCuota",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AreasComunes_IdCondominio",
                table: "AreasComunes",
                column: "IdCondominio");

            migrationBuilder.CreateIndex(
                name: "IX_AreasComunes_IdTipoAreaComun",
                table: "AreasComunes",
                column: "IdTipoAreaComun");

            migrationBuilder.CreateIndex(
                name: "IX_ArriendosAreaComun_IdAreaComun",
                table: "ArriendosAreaComun",
                column: "IdAreaComun");

            migrationBuilder.CreateIndex(
                name: "IX_ArriendosAreaComun_IdDomicilioHabitante",
                table: "ArriendosAreaComun",
                column: "IdDomicilioHabitante");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBancarias_IdBanco",
                table: "CuentasBancarias",
                column: "IdBanco");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBancarias_IdCondominio",
                table: "CuentasBancarias",
                column: "IdCondominio");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_IdDomicilio",
                table: "Cuotas",
                column: "IdDomicilio");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_IdValorCuota",
                table: "Cuotas",
                column: "IdValorCuota");

            migrationBuilder.CreateIndex(
                name: "IX_PagosCuotas_IdCuentaBancaria",
                table: "PagosCuotas",
                column: "IdCuentaBancaria");

            migrationBuilder.CreateIndex(
                name: "IX_PagosCuotas_IdCuota",
                table: "PagosCuotas",
                column: "IdCuota");

            migrationBuilder.CreateIndex(
                name: "IX_ValoresCuota_IdCondominio",
                table: "ValoresCuota",
                column: "IdCondominio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArriendosAreaComun");

            migrationBuilder.DropTable(
                name: "PagosCuotas");

            migrationBuilder.DropTable(
                name: "AreasComunes");

            migrationBuilder.DropTable(
                name: "CuentasBancarias");

            migrationBuilder.DropTable(
                name: "Cuotas");

            migrationBuilder.DropTable(
                name: "TiposAreaComun");

            migrationBuilder.DropTable(
                name: "Bancos");

            migrationBuilder.DropTable(
                name: "ValoresCuota");
        }
    }
}
