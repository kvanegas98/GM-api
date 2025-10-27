using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Ventas.Venta
{
    public class VentaViewModel
    {
        public int idventa { get; set; }
        public int idcliente { get; set; }
        public int idsucursal { get; set; }

        public string cliente { get; set; }
        public string sucursal { get; set; }
        public string num_documento { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string email { get; set; }
        public int idusuario { get; set; }
        public string usuario { get; set; }
        public string tipo_comprobante { get; set; }
        public string CodigoFactura { get; set; }

        public DateTime fecha_hora { get; set; }
        public string fechaexcel { get; set; }

        public decimal impuesto { get; set; }
        public decimal subTotal { get; set; }
        public decimal total { get; set; }

        public string estado { get; set; }
        public string nombreCliente { get; set; }
        public string departamento { get; set; }
        public string _telefono { get; set; }
        public string tipoenvio { get; set; }
        public decimal utilidad { get; set; }
        public decimal tasaCambio { get; set; }

        public decimal totalDolar { get; set; }



    }
}
