using Sistema.Entidades.Almacen;
using Sistema.Entidades.Usuarios;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Entidades.Ventas
{
    public class Abono
    {
        public int Id_Abono { get; set; }
        public int Id_Credito { get; set; }
        public int Id_Usuario { get; set; }
        public int Id_Venta { get; set; }
        public int Id_Estado { get; set; }
        public decimal Monto { get; set; }
        public decimal MontoDebido { get; set; }
        public string CodigoAbono { get; set; }
        public DateTime FechaDePago { get; set; }
        public Credito.Credito Credito { get; set; }
        public Usuario Usuario { get; set; }
        public Venta Venta { get; set; }
     //   public Ingreso Ingreso { get; set; }
        public Abono()
        {

        }

        public Abono(int id_Credito, int id_Usuario, decimal monto,int id_Venta, DateTime fechaDePago, string CodigoAbono, decimal MontoDebido)
        {
            Id_Credito = id_Credito;
            Id_Usuario = id_Usuario;
            Monto = monto;
            Id_Venta = id_Venta;
            FechaDePago = fechaDePago;
            this.CodigoAbono = CodigoAbono;
            this.MontoDebido = MontoDebido;
        }
    }
}
