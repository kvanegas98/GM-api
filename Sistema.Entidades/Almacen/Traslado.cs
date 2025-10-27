using Sistema.Entidades.Usuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sistema.Entidades.Almacen
{
    public class Traslado
    {
        public int IdTraslado { get; set; }
        public int IdSucursalSalida { get; set; }
        public int IdSucursalEntrada { get; set; }
        public int IdUsuario { get; set; }
        public Usuario Usuario { get; set; }
        [ForeignKey("IdSucursalEntrada")]
        public Sucursal Entrada { get; set; }
        [ForeignKey("IdSucursalSalida")]
        public Sucursal Salida { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }
        public string consecutivoTraslado { get; set; }

        public List<DetalleTraslado> DetalleTraslado { get; set; }
        public Traslado()
        {

        }
    }
}
