using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Almacen.Articulo
{
    public class ArticuloMovilViewModel
    {
        public ArticuloViewModel Articulo { get; set; }
        public List<StockDto> stocks { get; set; }
       
    }
}
