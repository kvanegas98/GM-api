using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class Sucursal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdSucursal",
                table: "venta",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "idsucursal",
                table: "usuario",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "sucursal",
                columns: table => new
                {
                    idSucursal = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    nombre = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sucursal", x => x.idSucursal);
                });

            migrationBuilder.CreateIndex(
                name: "IX_venta_IdSucursal",
                table: "venta",
                column: "IdSucursal");

            migrationBuilder.CreateIndex(
                name: "IX_usuario_idsucursal",
                table: "usuario",
                column: "idsucursal");

            migrationBuilder.AddForeignKey(
                name: "FK_usuario_sucursal_idsucursal",
                table: "usuario",
                column: "idsucursal",
                principalTable: "sucursal",
                principalColumn: "idSucursal",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_venta_sucursal_IdSucursal",
                table: "venta",
                column: "IdSucursal",
                principalTable: "sucursal",
                principalColumn: "idSucursal",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_usuario_sucursal_idsucursal",
                table: "usuario");

            migrationBuilder.DropForeignKey(
                name: "FK_venta_sucursal_IdSucursal",
                table: "venta");

            migrationBuilder.DropTable(
                name: "sucursal");

            migrationBuilder.DropIndex(
                name: "IX_venta_IdSucursal",
                table: "venta");

            migrationBuilder.DropIndex(
                name: "IX_usuario_idsucursal",
                table: "usuario");

            migrationBuilder.DropColumn(
                name: "IdSucursal",
                table: "venta");

            migrationBuilder.DropColumn(
                name: "idsucursal",
                table: "usuario");
        }
    }
}
