using Sistema.Entidades.Almacen;
using Sistema.Entidades.Ventas;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Entidades.Usuarios
{
    public class Sucursal
    {
        public int idSucursal { get; set; }
        [Required]
       
        public string nombre { get; set; }
        public bool EsVenta { get; set; }
        public ICollection<Venta> ventas { get; set; }
        public ICollection<Usuario> usuarios { get; set; }

    }
}
