using PruebaCondominios.Common.Constants;   
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaCondominios.Models
{
    public class Domicilios : EntidadAuditable
    {
        [Key]
        public int IdDomicilio { get; set; }

        [Required]
        [StringLength(20)]
        public string Numero { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Piso { get; set; }

        [StringLength(250)]
        public string? Descripcion { get; set; }

        public string Estado { get; set; } = EstadosGlobales.Activo;

        // ==========================================
        // RELACIÓN CON TIPO DOMICILIO
        // ==========================================

        [Required]
        public int IdTipoDomicilio { get; set; }

        [ForeignKey("IdTipoDomicilio")]
        public TipoDomicilio? TipoDomicilio { get; set; }

        // ==========================================
        // RELACIÓN CON BLOQUE
        // ==========================================

        [Required]
        public int IdBloque { get; set; }

        [ForeignKey("IdBloque")]
        public Bloque? Bloque { get; set; }

        public List<DomicilioHabitantes> DomicilioHabitantes { get; set; } = new();

        public List<Cuota> Cuotas { get; set; } = new();
    }
}