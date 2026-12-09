using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class ValorCuota : EntidadAuditable
    {
        [Key]
        public int IdValorCuota { get; set; }

        // RELACIÓN CON CONDOMINIO
        [Required]
        public int IdCondominio { get; set; }

        [ForeignKey(nameof(IdCondominio))]
        public Condominio? Condominio { get; set; }

        // VALOR DE LA ALÍCUOTA
        [Required]
        [Range(0.01, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Valor { get; set; }

        // FECHA DE INICIO DE VIGENCIA
        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        // FECHA DE FIN DE VIGENCIA
        [DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }

        // DESCRIPCIÓN
        [StringLength(250)]
        public string? Descripcion { get; set; }

        // ESTADO LÓGICO
        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<Cuota> Cuotas { get; set; } = new();
    }
}