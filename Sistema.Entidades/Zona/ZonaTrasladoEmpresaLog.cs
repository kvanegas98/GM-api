using System;

namespace Sistema.Entidades.Zona
{
    public class ZonaTrasladoEmpresaLog
    {
        public long id { get; set; }
        public Guid transfer_id { get; set; }
        public string evento { get; set; }
        public string detalle { get; set; }
        public DateTime creado_en { get; set; }
    }
}
