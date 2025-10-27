using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema.Web.Models.Boda
{
    public class GrupoViewModel
    {
        public int IdGrupo { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public string FamiliaOrigen { get; set; }
    }

    public class InvitadoViewModel
    {
        public int IdInvitado { get; set; }
        public string Nombre { get; set; }
        public int IdGrupo { get; set; }
        public int IdTipoInvitado { get; set; }
    }

    public class RespuestaViewModel
    {
        public int IdRespuesta { get; set; }
        public int IdInvitado { get; set; }
        public int IdGrupo { get; set; }
        public string ConfirmacionAsistencia { get; set; }
        public string Mensaje { get; set; }
    }

}
