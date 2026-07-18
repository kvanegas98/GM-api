using System;

namespace Sistema.Entidades.Almacen
{
    public class TrasladoEmpresaDetalle
    {
        public long id { get; set; }
        public Guid transfer_id { get; set; }
        public int? idarticulo { get; set; }
        public int? id_producto_zona { get; set; }
        public string nombre_producto { get; set; }
        public int cantidad { get; set; }
        public decimal? precio_venta { get; set; }
        public string estado_linea { get; set; }
        public TrasladoEmpresa Traslado { get; set; }
    }
}
