using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class ActualizandoCodigoFactura : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql
             (@"  
                     update venta set CodigoFactura = idventa
                ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
