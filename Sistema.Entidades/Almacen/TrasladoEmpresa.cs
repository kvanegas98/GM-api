using System;
using System.Collections.Generic;

namespace Sistema.Entidades.Almacen
{
    public class TrasladoEmpresa
    {
        public Guid transfer_id { get; set; }
        public string numero_traslado { get; set; }
        public string rol { get; set; }
        public string sistema_contraparte { get; set; }
        public int? sucursal_id { get; set; }
        public string sucursal_nombre { get; set; }
        public string descripcion { get; set; }
        public string estado { get; set; }
        public int intentos { get; set; }
        public string ultimo_error { get; set; }
        public DateTime? proximo_intento { get; set; }
        public string nombre_usuario { get; set; }
        public string cancelado_por { get; set; }
        public DateTime creado_en { get; set; }
        public DateTime actualizado_en { get; set; }
        public List<TrasladoEmpresaDetalle> Detalles { get; set; }
    }
}
