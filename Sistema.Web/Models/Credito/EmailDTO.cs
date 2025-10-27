using Microsoft.AspNetCore.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Credito
{
    public class EmailDTO
    {
        public string NombreProveedor { get; set; }
        public int Dias { get; set; }
        public decimal Deuda { get; set; }
        public decimal DeudaInicial { get; set; }
        public decimal TotalAbonado { get; set; }
        public int CantidadFacturas { get; set; }
        public int CantidadAbonos { get; set; }
      
    
    }
}
