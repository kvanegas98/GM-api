using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Almacen.Traslado
{
    public class ListarTrasladosViewModel
    {
        public int Id { get; set; }
        public int IdSucursalEntrada { get; set; }
        public int IdSucursalSalida { get; set; }
        public int IdTraslado { get; set; }
        public DateTime Fecha { get; set; }
        public int IdUsuario { get; set; }
        public string UserName { get; set; }
        public string NombreSucursalSalida { get; set; }
        public string NombreSucursalEntrada { get; set; }
        public ListarTrasladosViewModel()
        {

        }
    }
}
