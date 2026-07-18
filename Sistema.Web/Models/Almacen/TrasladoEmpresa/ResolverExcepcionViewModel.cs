using System.ComponentModel.DataAnnotations;

namespace Sistema.Web.Models.Almacen.TrasladoEmpresa
{
    public class ResolverExcepcionViewModel
    {
        [Required]
        public int idarticulo { get; set; }
    }
}
