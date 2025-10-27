using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class agregandoRelacionVentaAbonos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id_Venta",
                table: "Abono",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Abono_Id_Venta",
                table: "Abono",
                column: "Id_Venta");

            migrationBuilder.AddForeignKey(
                name: "FK_Abono_venta_Id_Venta",
                table: "Abono",
                column: "Id_Venta",
                principalTable: "venta",
                principalColumn: "idventa",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Abono_venta_Id_Venta",
                table: "Abono");

            migrationBuilder.DropIndex(
                name: "IX_Abono_Id_Venta",
                table: "Abono");

            migrationBuilder.DropColumn(
                name: "Id_Venta",
                table: "Abono");
        }
    }
}
