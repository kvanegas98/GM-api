using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Almacen.Articulo
{
    public class StockDto
    {
        public int Id { get; set; }
        public string sucursal { get; set; }
        public int stock { get; set; }
    }
}
