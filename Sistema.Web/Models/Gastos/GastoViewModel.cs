using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Gastos
{
    public class GastoViewModel
    {
        public int idgastos { get; set; }
        public int idcategoria { get; set; }
        public string categoria { get; set; }
        public string nombre { get; set; }
        public DateTime fecha_hora { get; set; }
        public decimal valor { get; set; }
        public string descripcion { get; set; }

       }
}
