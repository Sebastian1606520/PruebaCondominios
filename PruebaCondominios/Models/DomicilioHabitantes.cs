using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class DomicilioHabitantes : EntidadAuditable
    {
        [Key]
        public int IdDomicilioHabitante { get; set; }


        // ==========================================
        // DOMICILIO
        // ==========================================

        [Required]
        public int IdDomicilio { get; set; }

        [ForeignKey(nameof(IdDomicilio))]
        public Domicilios? Domicilio { get; set; }


        // ==========================================
        // HABITANTE
        // ==========================================

        [Required]
        public int IdHabitante { get; set; }

        [ForeignKey(nameof(IdHabitante))]
        public Habitante? Habitante { get; set; }


        // ==========================================
        // INFORMACIÓN DE LA OCUPACIÓN
        // ==========================================

        // Indica si el habitante es el titular del domicilio
        public bool EsTitular { get; set; } = false;

        // Cantidad de personas que habitarán el domicilio
        [Required]
        [Range(0, 50)]
        public int TotalHabitantes { get; set; } = 0;


        // ==========================================
        // FECHA DE REGISTRO
        // ==========================================

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaRegistro { get; set; } = DateTime.Today;


        // ==========================================
        // ESTADO DE DISPONIBILIDAD DEL DOMICILIO
        // ==========================================

        [Required]
        [StringLength(20)]
        public string EstadoOcupacion { get; set; }
            = EstadosDisponibilidadDomicilio.Disponible;


        // ==========================================
        // ESTADO LÓGICO
        // ==========================================

        // ACT = Activo
        // INA = Inactivo
        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<ArriendoAreaComun> ArriendosAreasComunes { get; set; } = new();
    }
}
