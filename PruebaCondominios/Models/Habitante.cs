using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;

namespace PruebaCondominios.Models
{
    public class Habitante : EntidadAuditable
    {
        [Key]
        public int IdHabitante { get; set; }

        [Required(ErrorMessage = "La cédula es obligatoria.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "La cédula debe tener exactamente 10 dígitos.")]
        [ValidarCedula]
        public string Cedula { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(150)]
        [EmailAddress]
        public string? Email { get; set; }

        public bool EsTitularContrato { get; set; } = false;

        [Required(ErrorMessage = "Debe seleccionar un tipo de habitante.")]
        public int IdTipoHabitante { get; set; }

        [ForeignKey(nameof(IdTipoHabitante))]
        public TipoHabitante? TipoHabitante { get; set; }

        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<DomicilioHabitantes> DomicilioHabitantes { get; set; } = new();
    }
}