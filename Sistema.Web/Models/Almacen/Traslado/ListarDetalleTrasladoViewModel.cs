using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Almacen.Traslado
{
    public class ListarDetalleTrasladoViewModel
    {
        public int Id { get; set; }
        public int ArticuloId { get; set; }
        public string NombreArticulo { get; set; }
        public int Cantidad { get; set; }
        public int TrasladoId { get; set; }
        public decimal PrecioVenta { get; set; }
        public ListarDetalleTrasladoViewModel()
        {

        }
    }
}
