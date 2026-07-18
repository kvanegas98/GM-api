using System;
using System.Collections.Generic;

namespace Sistema.Web.Models.Almacen.TrasladoEmpresa
{
    public class TrasladoEmpresaViewModel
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
        public List<DetalleLineaViewModel> detalles { get; set; }
    }

    public class TrasladoDetalleViewModel : TrasladoEmpresaViewModel
    {
        public List<LogViewModel> logs { get; set; }
        public List<ExcepcionViewModel> excepciones { get; set; }
    }

    public class DetalleLineaViewModel
    {
        public long id { get; set; }
        public int? idarticulo { get; set; }
        public int? id_producto_zona { get; set; }
        public string nombre_producto { get; set; }
        public int cantidad { get; set; }
        public decimal? precio_venta { get; set; }
        public string estado_linea { get; set; }
    }

    public class LogViewModel
    {
        public long id { get; set; }
        public string evento { get; set; }
        public string detalle { get; set; }
        public DateTime creado_en { get; set; }
    }

    public class ExcepcionViewModel
    {
        public long id { get; set; }
        public Guid transfer_id { get; set; }
        public string nombre_producto { get; set; }
        public string motivo { get; set; }
        public string estado { get; set; }
        public DateTime creado_en { get; set; }
        public DateTime? resuelto_en { get; set; }
    }

    public class AnularViewModel
    {
        public string cancelado_por { get; set; }
    }
}
