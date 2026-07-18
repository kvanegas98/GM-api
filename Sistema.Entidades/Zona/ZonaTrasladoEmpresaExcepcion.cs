using System;

namespace Sistema.Entidades.Zona
{
    public class ZonaTrasladoEmpresaExcepcion
    {
        public long id { get; set; }
        public Guid transfer_id { get; set; }
        public string nombre_producto { get; set; }
        public string motivo { get; set; }
        public string estado { get; set; }
        public DateTime creado_en { get; set; }
        public DateTime? resuelto_en { get; set; }
    }
}
