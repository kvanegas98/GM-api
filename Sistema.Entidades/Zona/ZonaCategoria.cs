using System.Collections.Generic;

namespace Sistema.Entidades.Zona
{
    public class ZonaCategoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public ICollection<ZonaProducto> Productos { get; set; }
    }
}
