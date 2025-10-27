using Sistema.Entidades.Almacen;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Entidades.Mobile
{
    public class ConfiguracionPrecioMobile
    {
        public int IdConfiguracionPrecioMobile { get; set; }
        [Required]
        public decimal aumento { get; set; }
        public DateTime fechaHora { get; set; }
        public bool activo { get; set; }
      
    }
}
