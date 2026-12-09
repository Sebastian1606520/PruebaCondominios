using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PruebaCondominios.Migrations
{
    /// <inheritdoc />
    public partial class TablaCondominiosE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Condominios");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Condominios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Condominios");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Condominios",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
