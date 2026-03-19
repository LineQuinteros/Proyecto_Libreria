using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Libreria.API.Migrations
{
    /// <inheritdoc />
    public partial class NuevaEstructuraLibroId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Prestamo_Libro_LibroTitulo_Libro",
                table: "Prestamo");

            migrationBuilder.DropIndex(
                name: "IX_Prestamo_LibroTitulo_Libro",
                table: "Prestamo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Libro",
                table: "Libro");

            migrationBuilder.DropColumn(
                name: "LibroTitulo_Libro",
                table: "Prestamo");

            migrationBuilder.RenameColumn(
                name: "stock_Libro",
                table: "Libro",
                newName: "Id");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Libro",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Libro",
                table: "Libro",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamo_LibroId",
                table: "Prestamo",
                column: "LibroId");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamo_Libro_LibroId",
                table: "Prestamo",
                column: "LibroId",
                principalTable: "Libro",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Prestamo_Libro_LibroId",
                table: "Prestamo");

            migrationBuilder.DropIndex(
                name: "IX_Prestamo_LibroId",
                table: "Prestamo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Libro",
                table: "Libro");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Libro",
                newName: "stock_Libro");

            migrationBuilder.AddColumn<string>(
                name: "LibroTitulo_Libro",
                table: "Prestamo",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "stock_Libro",
                table: "Libro",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Libro",
                table: "Libro",
                column: "Titulo_Libro");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamo_LibroTitulo_Libro",
                table: "Prestamo",
                column: "LibroTitulo_Libro");

            migrationBuilder.AddForeignKey(
                name: "FK_Prestamo_Libro_LibroTitulo_Libro",
                table: "Prestamo",
                column: "LibroTitulo_Libro",
                principalTable: "Libro",
                principalColumn: "Titulo_Libro");
        }
    }
}
