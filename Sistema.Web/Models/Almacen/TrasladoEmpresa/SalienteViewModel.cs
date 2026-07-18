using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sistema.Web.Models.Almacen.TrasladoEmpresa
{
    public class SalienteViewModel
    {
        [Required]
        public int sucursalOrigenId { get; set; }
        public string descripcion { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "Debe incluir al menos un artículo.")]
        public List<SalienteLineaViewModel> articulos { get; set; }
    }

    public class SalienteLineaViewModel
    {
        [Required]
        public int idarticulo { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
        public int cantidad { get; set; }
    }
}
