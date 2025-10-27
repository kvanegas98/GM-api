using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Credito
{
    public class CrearAbonoDto
    {
        public int Id_Usuario { get; set; }
        public int Id_Credito { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaDePago { get; set; }
        public CrearAbonoDto()
        {

        }
    }
}
