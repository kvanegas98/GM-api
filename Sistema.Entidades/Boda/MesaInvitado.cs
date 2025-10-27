using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Entidades.Boda
{
    public class MesaInvitado
    {
        public int MesaInvitadoId { get; set; }
        [Required]
        public int MesaId { get; set; }
        [Required]
        public int IdInvitado { get; set; }
    }
          
}
