using System.ComponentModel.DataAnnotations;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class TipoHabitante : EntidadAuditable
    {
        [Key]
        public int IdTipoHabitante { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<Habitante> Habitantes { get; set; } = new();
    }
}