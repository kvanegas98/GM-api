using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Web.Models.Ventas.Venta
{
    public class CrearViewModel
    {
        //Propiedades maestro
        [Required]
        public int idcliente { get; set; }
        [Required]
        public int idusuario { get; set; }
        public int? idsucursal { get; set; }
        [Required]
        public string tipo_comprobante { get; set; }

        [Required]
        public decimal impuesto { get; set; }
        [Required]
        public decimal total { get; set; }

        public string nombreCliente { get; set; }
        public string departamento { get; set; }
        public string _telefono { get; set; }
        public string tipoEnvio { get; set; }
        public decimal tasacambio { get; set; }
        public decimal totalDolar { get; set; }



        //Propiedades detalle
        [Required]
        public List<DetalleViewModel> detalles { get; set; }

    }
}
