using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Almacen.Traslado
{
    public class TrasladoViewModel
    {
        public int Id { get; set; }
        public int IdSucursalSalida { get; set; }
        public int IdSucursalEntrada { get; set; }
        public string SucursalEntrada { get; set; }
        public string SucursalSalida { get; set; }
        public int UsuarioId { get; set; }
        public string UserName { get; set; }
        public string estado { get; set; }
        public string consecutivo { get; set; }
        public DateTime Fecha { get; set; }
        public bool EsVenta { get; set; }


        public List<DetalleTrasladoViewModel> DetalleTraslado { get; set; }


        public TrasladoViewModel()
        {

        }
    }
}
