using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Ventas.Venta
{
    public class VentasDto
    {
        public int Id_Venta { get; set; }
        public string codigoFactura { get; set; }
        public decimal Total { get; set; }
        public DateTime Fecha { get; set; }
        public int? Id_Credito { get; set; }
        public string Usuario { get; set; }
        public VentasDto()
        {

        }
    }
}
