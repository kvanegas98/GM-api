using Microsoft.EntityFrameworkCore.Migrations;

namespace Sistema.Datos.Migrations
{
    public partial class populatingCreditoSucursal : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           // migrationBuilder.Sql(@"
           //   Declare @id int

           //     Declare articulo_cursor CURSOR FOR SELECT idarticulo from articulo
           //         open articulo_cursor 
           //             fetch next from articulo_cursor into @id
           //                 while @@FETCH_STATUS = 0
           //                     begin 
           //                         insert into sucursalArticulo values(1,@id,0)
           //                         fetch next from articulo_cursor into @id
           //                     end
           //         close articulo_cursor
           //     deallocate articulo_cursor
           //");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
