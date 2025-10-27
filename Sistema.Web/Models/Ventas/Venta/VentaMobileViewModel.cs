using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Ventas.Venta
{
    public class VentaMobileViewModel
    {
        public VentaViewModel venta { get; set; }
        public List<DetalleViewModel> detalles { get; set; }



    }
}
