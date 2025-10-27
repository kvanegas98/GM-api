using Sistema.Entidades.Ventas;
using Sistema.Web.Models.Ventas.Venta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Credito
{
    public class CreditosDto
    {
        public int Id_Credito { get; set; }
        public string NombreDeCliente { get; set; }
        public string NombreDeProveedor { get; set; }
        public TimeSpan DiasRestantes { get; set; }
        public int Dias { get; set; }
        //public string Dias { get; set; }
        public List<AbonoDto> Abonos { get; set; }
        public List<VentasDto> Ventas { get; set; }
        public int Id_Persona { get; set; }
        public decimal TotalAPagar { get; set; }
        public decimal Abono { get; set; }
        public decimal Pendiente { get; set; }
        public CreditosDto()
        {
            Pendiente = TotalAPagar - Abono;
            Abonos = new List<AbonoDto>();
            Ventas = new List<VentasDto>();
        }
        public CreditosDto(int id_Credito, string nombreDeCliente,string nombreDeProveedor, List<AbonoDto> abonos, int id_Persona)
        {
            Id_Credito = id_Credito;
            NombreDeCliente = nombreDeCliente;
            NombreDeProveedor = nombreDeProveedor;
            Abonos = abonos;
            Id_Persona = id_Persona;
            Pendiente = Abono - TotalAPagar;
            Abonos = new List<AbonoDto>();
            Ventas = new List<VentasDto>();
        }
    }
}
