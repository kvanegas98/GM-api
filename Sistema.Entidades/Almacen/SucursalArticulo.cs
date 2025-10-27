using Sistema.Entidades.Usuarios;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Entidades.Almacen
{
    public class SucursalArticulo
    {
        public int Id { get; set; }
        public int IdSucursal { get; set; }
        public int IdArticulo { get; set; }
        public int Stock { get; set; }
        public Sucursal Sucursal { get; set; }
        public Articulo Articulo { get; set; }
        public SucursalArticulo()
        {

        }
    }
}
