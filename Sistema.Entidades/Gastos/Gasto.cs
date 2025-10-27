using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Sistema.Entidades.Gastos
{
    public class Gasto
    {
		public int idgastos { get; set; }
        [Required]
        public int idcategoriagastos { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 3,
        ErrorMessage = "El nombre no debe de tener más de 50 caracteres, ni menos de 3 caracteres.")]
        public string nombre { get; set; }
        [Required]
        public DateTime fecha_hora { get; set; }
        [Required]
        public decimal valor { get; set; }
        
        public string descripcion { get; set; }
        
        

        public Categoriag categoria { get; set; }
    }
}
