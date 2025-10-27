using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class TrasladoscamposNuevos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "stock",
                table: "articulo");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Traslado",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "consecutivoTraslado",
                table: "Traslado",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                table: "articulo",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Traslado");

            migrationBuilder.DropColumn(
                name: "consecutivoTraslado",
                table: "Traslado");

            migrationBuilder.AlterColumn<string>(
                name: "descripcion",
                table: "articulo",
                nullable: true,
                oldClrType: typeof(string));

            migrationBuilder.AddColumn<int>(
                name: "stock",
                table: "articulo",
                nullable: false,
                defaultValue: 0);
        }
    }
}
