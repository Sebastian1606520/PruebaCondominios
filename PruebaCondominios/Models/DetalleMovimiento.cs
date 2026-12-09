using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class DetalleMovimiento : EntidadAuditable
    {
        [Key]
        public int IdDetalleMovimiento { get; set; }

        [Required]
        public int IdMovimiento { get; set; }

        [ForeignKey(nameof(IdMovimiento))]
        public Movimiento? Movimiento { get; set; }

        [Required]
        [StringLength(200)]
        public string Concepto { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal Cantidad { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal ValorUnitario { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal Subtotal { get; set; }

        [StringLength(250)]
        public string? Observacion { get; set; }

        public string Estado { get; set; } = EstadosGlobales.Activo;
    }
}