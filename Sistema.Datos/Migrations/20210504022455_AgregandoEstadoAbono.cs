using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class AgregandoEstadoAbono : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Id_Estado",
                table: "Abono",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Estado_Abono",
                columns: table => new
                {
                    Id_Estado = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estado_Abono", x => x.Id_Estado);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Estado_Abono");

            migrationBuilder.DropColumn(
                name: "Id_Estado",
                table: "Abono");
        }
    }
}
