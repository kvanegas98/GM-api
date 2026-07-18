using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Web.Models.Almacen.TrasladoEmpresa
{
    public class EntranteViewModel
    {
        [Required]
        public int sucursalDestinoId { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "Debe incluir al menos un producto.")]
        public List<EntranteLineaViewModel> productos { get; set; }
        public string nombre_usuario { get; set; }
    }

    public class EntranteLineaViewModel
    {
        [Required]
        public int idProductoZona { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public int cantidad { get; set; }
    }
}
