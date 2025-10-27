using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema.Entidades.Almacen
{
    public class DetalleTraslado
    {
        public int Id { get; set; }
        public int IdArticulo { get; set; }
        public int IdTraslado { get; set; }
        public int Cantidad { get; set; }
        public Articulo Articulo { get; set; }
        public Traslado Traslado { get; set; }
        public DetalleTraslado()
        {

        }
    }
}
