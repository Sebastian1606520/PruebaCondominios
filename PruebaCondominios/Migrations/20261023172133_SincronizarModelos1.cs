using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaCondominios.Migrations
{
    /// <inheritdoc />
    public partial class SincronizarModelos1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropIndex(
                name: "IX_PagosCuotas_CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas");

            migrationBuilder.DropIndex(
                name: "IX_Cuotas_DomiciliosIdDomicilio",
                table: "Cuotas");

            migrationBuilder.DropIndex(
                name: "IX_CuentasBancarias_CondominioIdCondominio",
                table: "CuentasBancarias");

            migrationBuilder.DropIndex(
                name: "IX_Bancos_CuentaBancariaIdCuentaBancaria",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "DomiciliosIdDomicilio",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "CondominioIdCondominio",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "CuentaBancariaIdCuentaBancaria",
                table: "Bancos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas",
                type: "int",
                nullable: true);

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

            migrationBuilder.AddColumn<int>(
                name: "CuentaBancariaIdCuentaBancaria",
                table: "Bancos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PagosCuotas_CuentaBancariaIdCuentaBancaria",
                table: "PagosCuotas",
                column: "CuentaBancariaIdCuentaBancaria");

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_DomiciliosIdDomicilio",
                table: "Cuotas",
                column: "DomiciliosIdDomicilio");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasBancarias_CondominioIdCondominio",
                table: "CuentasBancarias",
                column: "CondominioIdCondominio");

            migrationBuilder.CreateIndex(
                name: "IX_Bancos_CuentaBancariaIdCuentaBancaria",
                table: "Bancos",
                column: "CuentaBancariaIdCuentaBancaria");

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
    }
}
