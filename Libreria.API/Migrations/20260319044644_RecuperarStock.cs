using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Libreria.API.Migrations
{
    /// <inheritdoc />
    public partial class RecuperarStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "stock_Libro",
                table: "Libro",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "stock_Libro",
                table: "Libro");
        }
    }
}
