using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Credito
{
    public class AbonoDto
    {
        public int Id_Abono { get; set; }
        public string codigoAbono { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal Monto { get; set; }
        public int Id_Credito { get; set; }
        public string Usuario { get; set; }
        public AbonoDto()
        {

        }

    }
}
