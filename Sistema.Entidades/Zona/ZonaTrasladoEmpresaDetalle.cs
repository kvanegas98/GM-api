using System;

namespace Sistema.Entidades.Zona
{
    public class ZonaTrasladoEmpresaDetalle
    {
        public long id { get; set; }
        public Guid transfer_id { get; set; }
        public int? id_producto { get; set; }
        public string nombre_producto { get; set; }
        public int cantidad { get; set; }
        public decimal? precio { get; set; }
        public string estado_linea { get; set; }
    }
}
