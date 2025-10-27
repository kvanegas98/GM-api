using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class addingPersona_CreditoRelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id_Credito",
                table: "persona",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id_Persona",
                table: "Credito",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_persona_Id_Credito",
                table: "persona",
                column: "Id_Credito",
                unique: true,
                filter: "[Id_Credito] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_persona_Credito_Id_Credito",
                table: "persona",
                column: "Id_Credito",
                principalTable: "Credito",
                principalColumn: "Id_Credito",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_persona_Credito_Id_Credito",
                table: "persona");

            migrationBuilder.DropIndex(
                name: "IX_persona_Id_Credito",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "Id_Credito",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "Id_Persona",
                table: "Credito");
        }
    }
}
