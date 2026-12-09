using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaCondominios.Migrations
{
    /// <inheritdoc />
    public partial class PruebaCondominiosFP2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "ValoresCuota",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "ValoresCuota",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "ValoresCuota",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "ValoresCuota",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "ValoresCuota",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "ValoresCuota",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "ValoresCuota",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "ValoresCuota",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "ValoresCuota",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "ValoresCuota",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "TiposHabitante",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "TiposHabitante",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "TiposHabitante",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "TiposHabitante",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "TiposHabitante",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "TiposHabitante",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "TiposHabitante",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "TiposHabitante",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "TiposHabitante",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "TiposHabitante",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "TiposDomicilio",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "TiposDomicilio",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "TiposDomicilio",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "TiposDomicilio",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "TiposDomicilio",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "TiposDomicilio",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "TiposDomicilio",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "TiposDomicilio",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "TiposDomicilio",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "TiposDomicilio",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "TiposAreaComun",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "TiposAreaComun",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "TiposAreaComun",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "TiposAreaComun",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "TiposAreaComun",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "TiposAreaComun",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "TiposAreaComun",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "TiposAreaComun",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "TiposAreaComun",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "TiposAreaComun",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "PagosCuotas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "PagosCuotas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "PagosCuotas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "PagosCuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "PagosCuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "PagosCuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "PagosCuotas",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "PagosCuotas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "PagosCuotas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "PagosCuotas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Habitantes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "Habitantes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Habitantes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "Habitantes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "Habitantes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "Habitantes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "Habitantes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "Habitantes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "Habitantes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "Habitantes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "FormasPago",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "FormasPago",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "FormasPago",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "FormasPago",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "FormasPago",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "FormasPago",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "FormasPago",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "FormasPago",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "FormasPago",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "FormasPago",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Domicilios",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "Domicilios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Domicilios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "Domicilios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "Domicilios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "Domicilios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "Domicilios",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "Domicilios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "Domicilios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "Domicilios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "DomicilioHabitantes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "DomicilioHabitantes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "DomicilioHabitantes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "DomicilioHabitantes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "DomicilioHabitantes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "DomicilioHabitantes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "DomicilioHabitantes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "DomicilioHabitantes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "DomicilioHabitantes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "DomicilioHabitantes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Cuotas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "Cuotas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Cuotas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "Cuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "Cuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "Cuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "Cuotas",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "Cuotas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "Cuotas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "Cuotas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "CuentasBancarias",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "CuentasBancarias",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "CuentasBancarias",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "CuentasBancarias",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "CuentasBancarias",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "CuentasBancarias",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "CuentasBancarias",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "CuentasBancarias",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "CuentasBancarias",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "CuentasBancarias",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Condominios",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "Condominios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Condominios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "Condominios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "Condominios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "Condominios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "Condominios",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "Condominios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "Condominios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "Condominios",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Bloques",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "Bloques",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Bloques",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "Bloques",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "Bloques",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "Bloques",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "Bloques",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "Bloques",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "Bloques",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "Bloques",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Bancos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "Bancos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Bancos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "Bancos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "Bancos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "Bancos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "Bancos",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "Bancos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "Bancos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "Bancos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "ArriendosAreaComun",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "ArriendosAreaComun",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "ArriendosAreaComun",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "ArriendosAreaComun",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "ArriendosAreaComun",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "ArriendosAreaComun",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "ArriendosAreaComun",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "ArriendosAreaComun",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "ArriendosAreaComun",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "ArriendosAreaComun",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "AreasComunes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEliminacion",
                table: "AreasComunes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "AreasComunes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioCreacion",
                table: "AreasComunes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioEliminacion",
                table: "AreasComunes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdUsuarioModificacion",
                table: "AreasComunes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MensajeAuditoria",
                table: "AreasComunes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioCreacion",
                table: "AreasComunes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioEliminacion",
                table: "AreasComunes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreUsuarioModificacion",
                table: "AreasComunes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "ValoresCuota");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "TiposHabitante");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "TiposDomicilio");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "TiposAreaComun");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "PagosCuotas");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "Habitantes");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "FormasPago");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "Domicilios");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "DomicilioHabitantes");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "CuentasBancarias");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "Condominios");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "Bloques");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "Bancos");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "ArriendosAreaComun");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "FechaEliminacion",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioCreacion",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioEliminacion",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "IdUsuarioModificacion",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "MensajeAuditoria",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioCreacion",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioEliminacion",
                table: "AreasComunes");

            migrationBuilder.DropColumn(
                name: "NombreUsuarioModificacion",
                table: "AreasComunes");
        }
    }
}
