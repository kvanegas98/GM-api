using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Entidades.Boda
{
    public class Invitado
    {
        public int IdInvitado { get; set; }
        [Required]
        public string Nombre { get; set; }
        [StringLength(256)]
        public int IdGrupo { get; set; }
        public bool extranjero { get; set; }
        public Grupo Grupo { get; set; }
        public ICollection<Respuesta> respuestas { get; set; }
    }
}
