using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sistema_de_ventas.Migrations
{
    /// <inheritdoc />
    public partial class AgregarNombreImagen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NombreImagen",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreImagen",
                table: "Productos");
        }
    }
}
