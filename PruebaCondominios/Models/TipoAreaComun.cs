using System.ComponentModel.DataAnnotations;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class TipoAreaComun : EntidadAuditable
    {
        [Key]
        public int IdTipoAreaComun { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        public string Estado { get; set; } = EstadosGlobales.Activo;

        // RELACIÓN CON ÁREAS COMUNES
        public List<AreaComun> AreasComunes { get; set; } = new();
    }
}