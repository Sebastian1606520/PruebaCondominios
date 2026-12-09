using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class ComprobantePago : EntidadAuditable
    {
        [Key]
        public int IdComprobantePago { get; set; }

        [Required]
        public int IdPagoCuota { get; set; }

        [ForeignKey(nameof(IdPagoCuota))]
        public PagoCuota? PagoCuota { get; set; }

        [Required]
        [StringLength(30)]
        public string NumeroComprobante { get; set; } = string.Empty;

        [Required]
        public DateTime FechaEmision { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal Valor { get; set; }

        [Required]
        [StringLength(20)]
        public string EstadoComprobante { get; set; }
            = EstadosFinancieros.ComprobanteEmitido;

        [StringLength(250)]
        public string? Observacion { get; set; }

        public string Estado { get; set; } = EstadosGlobales.Activo;
    }
}