using Sistema.Entidades.Almacen;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Entidades.Ventas.Credito
{
    public class Credito
    {
        public int Id_Credito { get; set; }
        public int Id_Estado { get; set; }
        public int Id_Persona { get; set; }
        public DateTime? PrimerCredito { get; set; }
        public ICollection<Venta> Ventas { get; set; }
        public ICollection<Ingreso> Ingresos { get; set; }
        public ICollection<Abono> Abonos { get; set; }
        public ICollection<AbonoProveedor> AbonosProveedor { get; set; }
        public EstadoCredito Estado { get; set; }
        public Persona Persona { get; set; }
        public Credito()
        {
            Ventas = new HashSet<Venta>();
            Ingresos = new HashSet<Ingreso>();
            Abonos = new HashSet<Abono>();
            AbonosProveedor = new HashSet<AbonoProveedor>();
        }
        public Credito(int Id_Estado, int Id_Persona, DateTime _primerCredito)
        {
            this.Id_Estado = Id_Estado;
            this.Id_Persona = Id_Persona;
            this.PrimerCredito = _primerCredito;
            Ventas = new HashSet<Venta>();
            Ingresos = new HashSet<Ingreso>();
            Abonos = new HashSet<Abono>();
            AbonosProveedor = new HashSet<AbonoProveedor>();
        }
    }
}
