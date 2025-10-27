using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Entidades.Boda
{
    public class Grupo
    {
        public int IdGrupo { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string FamiliaOrigen { get; set; }
        public string telefono { get; set; }
        public ICollection<Invitado> invitados { get; set; }
        public ICollection<Respuesta> respuestas { get; set; }
    }
}
