using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Gastos
{
    public class ActualizarViewModel
    {

        [Required]
        public int idgastos { get; set; }
        [Required]
        public int idcategoriagastos { get; set; }
       
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "El nombre no debe de tener más de 50 caracteres, ni menos de 3 caracteres.")]
        public string nombre { get; set; }
        [Required]
        public DateTime fecha_hora { get; set; }
        [Required]
        public decimal valor { get; set; }
        public string descripcion { get; set; }
        
    }
}
