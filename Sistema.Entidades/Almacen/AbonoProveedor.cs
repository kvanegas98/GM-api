using Sistema.Entidades.Almacen;
using Sistema.Entidades.Usuarios;
using Sistema.Entidades.Ventas.Credito;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Entidades.Almacen
{
    public class AbonoProveedor
    {
        public int Id_Abono { get; set; }
        public int Id_Credito { get; set; }
        public int Id_Usuario { get; set; }
        public int Id_Ingreso { get; set; }
        public int Id_Estado { get; set; }
        public decimal Monto { get; set; }
        public decimal MontoDebido { get; set; }
        public string CodigoAbono { get; set; }
        public DateTime FechaDePago { get; set; }
        public Credito Credito { get; set; }
        public Usuario Usuario { get; set; }
        public Ingreso Ingreso { get; set; }
        public AbonoProveedor()
        {

        }

        public AbonoProveedor(int id_Credito, int id_Usuario, decimal monto,int id_Ingreso, DateTime fechaDePago, string CodigoAbono, decimal MontoDebido, int idEstado)
        {
            Id_Credito = id_Credito;
            Id_Usuario = id_Usuario;
            Monto = monto;
            Id_Ingreso = id_Ingreso;
            FechaDePago = fechaDePago;
            Id_Estado = idEstado;
            this.CodigoAbono = CodigoAbono;
            this.MontoDebido = MontoDebido;
        }
    }
}
