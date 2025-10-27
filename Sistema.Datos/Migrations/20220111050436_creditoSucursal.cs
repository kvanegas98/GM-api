using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class creditoSucursal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sucursalArticulo",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    IdSucursal = table.Column<int>(nullable: false),
                    IdArticulo = table.Column<int>(nullable: false),
                    Stock = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sucursalArticulo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sucursalArticulo_articulo_IdArticulo",
                        column: x => x.IdArticulo,
                        principalTable: "articulo",
                        principalColumn: "idarticulo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sucursalArticulo_sucursal_IdSucursal",
                        column: x => x.IdSucursal,
                        principalTable: "sucursal",
                        principalColumn: "idSucursal",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sucursalArticulo_IdArticulo",
                table: "sucursalArticulo",
                column: "IdArticulo");

            migrationBuilder.CreateIndex(
                name: "IX_sucursalArticulo_IdSucursal",
                table: "sucursalArticulo",
                column: "IdSucursal");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sucursalArticulo");
        }
    }
}
