using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class creditoProveedor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdCredito",
                table: "ingreso",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Ingresoidingreso",
                table: "Abono",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ingreso_IdCredito",
                table: "ingreso",
                column: "IdCredito");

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

            migrationBuilder.AddForeignKey(
                name: "FK_ingreso_Credito_IdCredito",
                table: "ingreso",
                column: "IdCredito",
                principalTable: "Credito",
                principalColumn: "Id_Credito",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Abono_ingreso_Ingresoidingreso",
                table: "Abono");

            migrationBuilder.DropForeignKey(
                name: "FK_ingreso_Credito_IdCredito",
                table: "ingreso");

            migrationBuilder.DropIndex(
                name: "IX_ingreso_IdCredito",
                table: "ingreso");

            migrationBuilder.DropIndex(
                name: "IX_Abono_Ingresoidingreso",
                table: "Abono");

            migrationBuilder.DropColumn(
                name: "IdCredito",
                table: "ingreso");

            migrationBuilder.DropColumn(
                name: "Ingresoidingreso",
                table: "Abono");
        }
    }
}
