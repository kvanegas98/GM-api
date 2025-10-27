using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class Traslados : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Traslado",
                columns: table => new
                {
                    IdTraslado = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    IdSucursalSalida = table.Column<int>(nullable: false),
                    IdSucursalEntrada = table.Column<int>(nullable: false),
                    IdUsuario = table.Column<int>(nullable: false),
                    Fecha = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Traslado", x => x.IdTraslado);
                    table.ForeignKey(
                        name: "FK_Traslado_sucursal_IdSucursalEntrada",
                        column: x => x.IdSucursalEntrada,
                        principalTable: "sucursal",
                        principalColumn: "idSucursal",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Traslado_sucursal_IdSucursalSalida",
                        column: x => x.IdSucursalSalida,
                        principalTable: "sucursal",
                        principalColumn: "idSucursal"
                        );
                    table.ForeignKey(
                        name: "FK_Traslado_usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "usuario",
                        principalColumn: "idusuario"
                        );
                });

            migrationBuilder.CreateTable(
                name: "DetalleTraslado",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    IdArticulo = table.Column<int>(nullable: false),
                    IdTraslado = table.Column<int>(nullable: false),
                    Cantidad = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleTraslado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetalleTraslado_articulo_IdArticulo",
                        column: x => x.IdArticulo,
                        principalTable: "articulo",
                        principalColumn: "idarticulo",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetalleTraslado_Traslado_IdTraslado",
                        column: x => x.IdTraslado,
                        principalTable: "Traslado",
                        principalColumn: "IdTraslado",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetalleTraslado_IdArticulo",
                table: "DetalleTraslado",
                column: "IdArticulo");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleTraslado_IdTraslado",
                table: "DetalleTraslado",
                column: "IdTraslado");

            migrationBuilder.CreateIndex(
                name: "IX_Traslado_IdSucursalEntrada",
                table: "Traslado",
                column: "IdSucursalEntrada");

            migrationBuilder.CreateIndex(
                name: "IX_Traslado_IdSucursalSalida",
                table: "Traslado",
                column: "IdSucursalSalida");

            migrationBuilder.CreateIndex(
                name: "IX_Traslado_IdUsuario",
                table: "Traslado",
                column: "IdUsuario");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetalleTraslado");

            migrationBuilder.DropTable(
                name: "Traslado");
        }
    }
}
