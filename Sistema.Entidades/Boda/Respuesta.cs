using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Entidades.Boda
{
    public class Respuesta
    {
        public int IdRespuesta { get; set; }
        [Required]
        public int IdInvitado { get; set; }
        [Required]
        public int IdGrupo { get; set; }
        public bool Confirmado { get; set; }
        public string ConfirmacionAsistencia { get; set; }
        public string Mensaje { get; set; }}
          
}
public class GuestRequest
{
    public List<string> Fields { get; set; }
}