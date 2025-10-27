using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Credito
{
    public class AbonoFacturaDto
    {
        public int IdAbono { get; set; }
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
        public int IdEstado { get; set; }
        public string Codigo { get; set; }
        public string Usuario { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreCliente { get; set; }
        public decimal MontoAbonado { get; set; }
        public decimal MontoAbono { get; set; }
        public decimal DeudaInicial { get; set; }
        public decimal DeudaPendiente { get; set; }
        public decimal Pendiente { get; set; }
        public AbonoFacturaDto()
        {

        }
    }
}
