using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaCondominios.Migrations
{
    /// <inheritdoc />
    public partial class SincronizarModelos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cuotas_IdDomicilio",
                table: "Cuotas");

            migrationBuilder.DropIndex(
                name: "IX_CuentasBancarias_IdCondominio",
                table: "CuentasBancarias");

            migrationBuilder.AddColumn<int>(
                name: "CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstadoPago",
                table: "PagosCuotas",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DomiciliosIdDomicilio",
                table: "Cuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CondominioIdCondominio",
                table: "CuentasBancarias",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SaldoInicial",
                table: "CuentasBancarias",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "CuentaBancariaIdCuentaBancaria",
                table: "Bancos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ComprobantesPago",
                columns: table => new
                {
                    IdComprobantePago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPagoCuota = table.Column<int>(type: "int", nullable: false),
                    NumeroComprobante = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EstadoComprobante = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdUsuarioCreacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioCreacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioModificacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioModificacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioEliminacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioEliminacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MensajeAuditoria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComprobantesPago", x => x.IdComprobantePago);
                    table.ForeignKey(
                        name: "FK_ComprobantesPago_PagosCuotas_IdPagoCuota",
                        column: x => x.IdPagoCuota,
                        principalTable: "PagosCuotas",
                        principalColumn: "IdPagoCuota",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposMovimiento",
                columns: table => new
                {
                    IdTipoMovimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Naturaleza = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdUsuarioCreacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioCreacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioModificacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioModificacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioEliminacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioEliminacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MensajeAuditoria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposMovimiento", x => x.IdTipoMovimiento);
                });

            migrationBuilder.CreateTable(
                name: "Movimientos",
                columns: table => new
                {
                    IdMovimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTipoMovimiento = table.Column<int>(type: "int", nullable: false),
                    IdCuentaBancaria = table.Column<int>(type: "int", nullable: false),
                    NumeroMovimiento = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ValorTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EstadoMovimiento = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    IdPagoCuota = table.Column<int>(type: "int", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdUsuarioCreacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioCreacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioModificacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioModificacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioEliminacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioEliminacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MensajeAuditoria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimientos", x => x.IdMovimiento);
                    table.ForeignKey(
                        name: "FK_Movimientos_CuentasBancarias_IdCuentaBancaria",
                        column: x => x.IdCuentaBancaria,
                        principalTable: "CuentasBancarias",
                        principalColumn: "IdCuentaBancaria",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimientos_PagosCuotas_IdPagoCuota",
                        column: x => x.IdPagoCuota,
                        principalTable: "PagosCuotas",
                        principalColumn: "IdPagoCuota",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimientos_TiposMovimiento_IdTipoMovimiento",
                        column: x => x.IdTipoMovimiento,
                        principalTable: "TiposMovimiento",
                        principalColumn: "IdTipoMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleMovimientos",
                columns: table => new
                {
                    IdDetalleMovimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdUsuarioCreacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioCreacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioModificacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioModificacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaEliminacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioEliminacion = table.Column<int>(type: "int", nullable: true),
                    NombreUsuarioEliminacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MensajeAuditoria = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleMovimientos", x => x.IdDetalleMovimiento);
                    table.ForeignKey(
                        name: "FK_DetalleMovimientos_Movimientos_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "Movimientos",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PagosCuotas_CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas",
                column: "CuentaBancariaIdCuentaBancaria");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_DomiciliosIdDomicilio",
                table: "Cuotas",
                column: "DomiciliosIdDomicilio");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_IdDomicilio_Anio_Mes",
                table: "Cuotas",
                columns: new[] { "IdDomicilio", "Anio", "Mes" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBancarias_CondominioIdCondominio",
                table: "CuentasBancarias",
                column: "CondominioIdCondominio");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBancarias_IdCondominio_NumeroCuenta",
                table: "CuentasBancarias",
                columns: new[] { "IdCondominio", "NumeroCuenta" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bancos_CuentaBancariaIdCuentaBancaria",
                table: "Bancos",
                column: "CuentaBancariaIdCuentaBancaria");

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesPago_IdPagoCuota",
                table: "ComprobantesPago",
                column: "IdPagoCuota",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComprobantesPago_NumeroComprobante",
                table: "ComprobantesPago",
                column: "NumeroComprobante",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetalleMovimientos_IdMovimiento",
                table: "DetalleMovimientos",
                column: "IdMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_IdCuentaBancaria",
                table: "Movimientos",
                column: "IdCuentaBancaria");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_IdPagoCuota",
                table: "Movimientos",
                column: "IdPagoCuota",
                unique: true,
                filter: "[IdPagoCuota] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_IdTipoMovimiento",
                table: "Movimientos",
                column: "IdTipoMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_NumeroMovimiento",
                table: "Movimientos",
                column: "NumeroMovimiento",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Bancos_CuentasBancarias_CuentaBancariaIdCuentaBancaria",
                table: "Bancos",
                column: "CuentaBancariaIdCuentaBancaria",
                principalTable: "CuentasBancarias",
                principalColumn: "IdCuentaBancaria");

            migrationBuilder.AddForeignKey(
                name: "FK_CuentasBancarias_Condominios_CondominioIdCondominio",
                table: "CuentasBancarias",
                column: "CondominioIdCondominio",
                principalTable: "Condominios",
                principalColumn: "IdCondominio");

            migrationBuilder.AddForeignKey(
                name: "FK_Cuotas_Domicilios_DomiciliosIdDomicilio",
                table: "Cuotas",
                column: "DomiciliosIdDomicilio",
                principalTable: "Domicilios",
                principalColumn: "IdDomicilio");

            migrationBuilder.AddForeignKey(
                name: "FK_PagosCuotas_CuentasBancarias_CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas",
                column: "CuentaBancariaIdCuentaBancaria",
                principalTable: "CuentasBancarias",
                principalColumn: "IdCuentaBancaria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bancos_CuentasBancarias_CuentaBancariaIdCuentaBancaria",
                table: "Bancos");

            migrationBuilder.DropForeignKey(
                name: "FK_CuentasBancarias_Condominios_CondominioIdCondominio",
                table: "CuentasBancarias");

            migrationBuilder.DropForeignKey(
                name: "FK_Cuotas_Domicilios_DomiciliosIdDomicilio",
                table: "Cuotas");

            migrationBuilder.DropForeignKey(
                name: "FK_PagosCuotas_CuentasBancarias_CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas");

            migrationBuilder.DropTable(
                name: "ComprobantesPago");

            migrationBuilder.DropTable(
                name: "DetalleMovimientos");

            migrationBuilder.DropTable(
                name: "Movimientos");

            migrationBuilder.DropTable(
                name: "TiposMovimiento");

            migrationBuilder.DropIndex(
                name: "IX_PagosCuotas_CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas");

            migrationBuilder.DropIndex(
                name: "IX_Cuotas_DomiciliosIdDomicilio",
                table: "Cuotas");

            migrationBuilder.DropIndex(
                name: "IX_Cuotas_IdDomicilio_Anio_Mes",
                table: "Cuotas");

            migrationBuilder.DropIndex(
                name: "IX_CuentasBancarias_CondominioIdCondominio",
                table: "CuentasBancarias");

            migrationBuilder.DropIndex(
                name: "IX_CuentasBancarias_IdCondominio_NumeroCuenta",
                table: "CuentasBancarias");

            migrationBuilder.DropIndex(
                name: "IX_Bancos_CuentaBancariaIdCuentaBancaria",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "EstadoPago",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "DomiciliosIdDomicilio",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "CondominioIdCondominio",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "SaldoInicial",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "CuentaBancariaIdCuentaBancaria",
                table: "Bancos");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_IdDomicilio",
                table: "Cuotas",
                column: "IdDomicilio");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBancarias_IdCondominio",
                table: "CuentasBancarias",
                column: "IdCondominio");
        }
    }
}
