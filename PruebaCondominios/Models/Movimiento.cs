using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.Identity.Client;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class Movimiento : EntidadAuditable
    {
        [Key]
        public int IdMovimiento { get; set; }

        [Required]
        public int IdTipoMovimiento { get; set; }

        [ForeignKey(nameof(IdTipoMovimiento))]
        public TipoMovimiento? TipoMovimiento { get; set; }

        [Required]
        public int IdCuentaBancaria { get; set; }

        [ForeignKey(nameof(IdCuentaBancaria))]
        public CuentaBancaria? CuentaBancaria { get; set; }

        [Required]
        [StringLength(30)]
        public string NumeroMovimiento { get; set; } = string.Empty;

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(200)]
        public string Concepto { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal ValorTotal { get; set; }

        [StringLength(250)]
        public string? Observacion { get; set; }

        [Required]
        [StringLength(3)]
        public string EstadoMovimiento { get; set; }
            = EstadosFinancieros.Pendiente;

        // Se utiliza cuando el movimiento proviene
        // del pago de una cuota.
        public int? IdPagoCuota { get; set; }

        [ForeignKey(nameof(IdPagoCuota))]
        public PagoCuota? PagoCuota { get; set; }

        public List<DetalleMovimiento> DetallesMovimiento { get; set; } = new();

        public string Estado { get; set; } = EstadosGlobales.Activo;
    }
}