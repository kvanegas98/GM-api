using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Entidades.Boda
{
    public class Mesa
    {
        public int MesaId { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string FamiliaOrigen { get; set; }
        //public ICollection<Invitado> invitados { get; set; }
        //public ICollection<Respuesta> respuestas { get; set; }
    }
}
