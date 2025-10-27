using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class AgregandoCodigoDeAbono : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoAbono",
                table: "Abono",
                maxLength: 10,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Abono_CodigoAbono",
                table: "Abono",
                column: "CodigoAbono",
                unique: true,
                filter: "[CodigoAbono] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Abono_CodigoAbono",
                table: "Abono");

            migrationBuilder.DropColumn(
                name: "CodigoAbono",
                table: "Abono");
        }
    }
}
