using PruebaCondominios.Common.Constants;
using PruebaCondominios.Common.Extensions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaCondominios.Models
{
    public class ArriendoAreaComun : EntidadAuditable
    {
        [Key]
        public int IdArriendoAreaComun { get; set; }

        // RELACIÓN CON ÁREA COMÚN
        [Required]
        public int IdAreaComun { get; set; }

        [ForeignKey(nameof(IdAreaComun))]
        public AreaComun? AreaComun { get; set; }

        // RELACIÓN CON DOMICILIO-HABITANTE
        [Required]
        public int IdDomicilioHabitante { get; set; }

        [ForeignKey(nameof(IdDomicilioHabitante))]
        public DomicilioHabitantes? DomicilioHabitante { get; set; }

        // FECHA DEL ARRIENDO
        [Required]
        [DataType(DataType.Date)]
        [FechaNoPasada(ErrorMessage = "La fecha de reserva no puede ser anterior al día de hoy.")]
        public DateTime Fecha { get; set; } = DateTime.Today;

        // HORA DE INICIO
        [Required]
        public TimeSpan HoraInicio { get; set; }

        // HORA DE FINALIZACIÓN
        [Required]
        public TimeSpan HoraFin { get; set; }

        // PRECIO POR HORA UTILIZADO EN EL ARRIENDO
        [Required]
        [Range(0, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioHora { get; set; }

        // TOTAL DEL ARRIENDO
        [Required]
        [Range(0, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        // ESTADO DEL ARRIENDO
        [Required]
        [StringLength(20)]
        public string EstadoArriendo { get; set; }
            = EstadosArriendoAreaComun.Alquilado;

        // FECHA EN QUE SE LIBERÓ EL ÁREA
        public DateTime? FechaLiberacion { get; set; }

        // ESTADO LÓGICO
        public string Estado { get; set; } = EstadosGlobales.Activo;
    }
}