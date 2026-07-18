using System;

namespace Sistema.Entidades.Zona
{
    public class ZonaProducto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int CategoriaId { get; set; }
        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
        public string SKU { get; set; }
        public int Stock { get; set; }
        public decimal? PrecioCompra { get; set; }
        public ZonaCategoria Categoria { get; set; }
    }
}
