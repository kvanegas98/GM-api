using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class AbonoProveedor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Abono_ingreso_Ingresoidingreso",
                table: "Abono");

            migrationBuilder.DropIndex(
                name: "IX_Abono_Ingresoidingreso",
                table: "Abono");

            migrationBuilder.DropColumn(
                name: "Ingresoidingreso",
                table: "Abono");

            migrationBuilder.CreateTable(
                name: "AbonoProveedor",
                columns: table => new
                {
                    Id_Abono = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Id_Credito = table.Column<int>(nullable: false),
                    Id_Usuario = table.Column<int>(nullable: false),
                    Id_Ingreso = table.Column<int>(nullable: false),
                    Id_Estado = table.Column<int>(nullable: false),
                    Monto = table.Column<decimal>(nullable: false),
                    MontoDebido = table.Column<decimal>(nullable: false),
                    CodigoAbono = table.Column<string>(maxLength: 10, nullable: true),
                    FechaDePago = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbonoProveedor", x => x.Id_Abono);
                    table.ForeignKey(
                        name: "FK_AbonoProveedor_Credito_Id_Credito",
                        column: x => x.Id_Credito,
                        principalTable: "Credito",
                        principalColumn: "Id_Credito",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AbonoProveedor_ingreso_Id_Ingreso",
                        column: x => x.Id_Ingreso,
                        principalTable: "ingreso",
                        principalColumn: "idingreso",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AbonoProveedor_usuario_Id_Usuario",
                        column: x => x.Id_Usuario,
                        principalTable: "usuario",
                        principalColumn: "idusuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AbonoProveedor_CodigoAbono",
                table: "AbonoProveedor",
                column: "CodigoAbono",
                unique: true,
                filter: "[CodigoAbono] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AbonoProveedor_Id_Credito",
                table: "AbonoProveedor",
                column: "Id_Credito");

            migrationBuilder.CreateIndex(
                name: "IX_AbonoProveedor_Id_Ingreso",
                table: "AbonoProveedor",
                column: "Id_Ingreso");

            migrationBuilder.CreateIndex(
                name: "IX_AbonoProveedor_Id_Usuario",
                table: "AbonoProveedor",
                column: "Id_Usuario");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AbonoProveedor");

            migrationBuilder.AddColumn<int>(
                name: "Ingresoidingreso",
                table: "Abono",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Abono_Ingresoidingreso",
                table: "Abono",
                column: "Ingresoidingreso");

            migrationBuilder.AddForeignKey(
                name: "FK_Abono_ingreso_Ingresoidingreso",
                table: "Abono",
                column: "Ingresoidingreso",
                principalTable: "ingreso",
                principalColumn: "idingreso",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
