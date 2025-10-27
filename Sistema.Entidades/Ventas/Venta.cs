using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Sistema.Entidades.Usuarios;

namespace Sistema.Entidades.Ventas
{
    public class Venta
    {
        public int idventa { get; set; }
        [Required]
        public int idcliente { get; set; }
        public int? IdCredito { get; set; }
        public int? IdSucursal { get; set; }
        [Required]
        public int idusuario { get; set; }
        [Required]
        public string tipo_comprobante { get; set; }
        [Required]
        public DateTime fecha_hora { get; set; }
        [Required]
        public decimal impuesto { get; set; }
        [Required]
        public decimal total { get; set; }
        [Required]
        public string estado { get; set; }
        public string CodigoFactura { get; set; }

        public string nombreCliente { get; set; }
        public string departamento { get; set; }
        public string telefono { get; set; }
        public string tipo_envio { get; set; }
        public decimal utilidad { get; set; }
        public decimal tasaCambio { get; set; }
        public decimal totalDolar { get; set; }





        public ICollection<DetalleVenta> detalles { get; set; }
        public ICollection<Abono> Abonos { get; set; }
        public Sucursal sucursal { get; set; }
        public Usuario usuario { get; set; }
        public Persona persona { get; set; }
        public Credito.Credito Credito { get; set; }
        public Venta()
        {
            detalles = new HashSet<DetalleVenta>();
            Abonos = new HashSet<Abono>();
        }
    }
}
