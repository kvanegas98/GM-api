using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class AgregandoCreditoYEstado : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdCredito",
                table: "venta",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Estado_Credito",
                columns: table => new
                {
                    Id_Estado = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estado_Credito", x => x.Id_Estado);
                });

            migrationBuilder.CreateTable(
                name: "Credito",
                columns: table => new
                {
                    Id_Credito = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Id_Estado = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Credito", x => x.Id_Credito);
                    table.ForeignKey(
                        name: "FK_Credito_Estado_Credito_Id_Estado",
                        column: x => x.Id_Estado,
                        principalTable: "Estado_Credito",
                        principalColumn: "Id_Estado",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_venta_IdCredito",
                table: "venta",
                column: "IdCredito");

            migrationBuilder.CreateIndex(
                name: "IX_Credito_Id_Estado",
                table: "Credito",
                column: "Id_Estado");

            migrationBuilder.AddForeignKey(
                name: "FK_venta_Credito_IdCredito",
                table: "venta",
                column: "IdCredito",
                principalTable: "Credito",
                principalColumn: "Id_Credito",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_venta_Credito_IdCredito",
                table: "venta");

            migrationBuilder.DropTable(
                name: "Credito");

            migrationBuilder.DropTable(
                name: "Estado_Credito");

            migrationBuilder.DropIndex(
                name: "IX_venta_IdCredito",
                table: "venta");

            migrationBuilder.DropColumn(
                name: "IdCredito",
                table: "venta");
        }
    }
}
