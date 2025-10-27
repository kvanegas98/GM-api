using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Almacen.Articulo
{
    public class ArticuloViewModel
    {
        public int idarticulo { get; set; }
        public int idcategoria { get; set; }
        public string categoria { get; set; }
        public string codigo { get; set; }
        public string nombre { get; set; }
        public decimal precio_venta { get; set; }
        public decimal stock { get; set; }

        public List<StockDto> stocks { get; set; }
        public string descripcion { get; set; }
        public bool condicion { get; set; }
        public decimal precio_compra { get; set; }
        public int idSucursal { get; set; }
        public string sucursal { get; set; }
        public DateTime? fecha_hora { get; set; }
    }
}
