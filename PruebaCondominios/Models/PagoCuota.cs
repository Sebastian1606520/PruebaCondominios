using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class PagoCuota : EntidadAuditable
    {
        [Key]
        public int IdPagoCuota { get; set; }

        // RELACIÓN CON CUOTA
        [Required]
        public int IdCuota { get; set; }

        [ForeignKey(nameof(IdCuota))]
        public Cuota? Cuota { get; set; }

        // RELACIÓN CON CUENTA BANCARIA
        [Required]
        public int IdCuentaBancaria { get; set; }

        [ForeignKey(nameof(IdCuentaBancaria))]
        public CuentaBancaria? CuentaBancaria { get; set; }

        // RELACIÓN CON FORMA DE PAGO
        [Required]
        public int IdFormaPago { get; set; }

        [ForeignKey(nameof(IdFormaPago))]
        public FormaPago? FormaPago { get; set; }

        // VALOR PAGADO
        [Required]
        [Range(0.01, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal ValorPagado { get; set; }

        // FECHA DEL PAGO
        [Required]
        public DateTime FechaPago { get; set; } = DateTime.Now;

        // REFERENCIA DEL DEPÓSITO / TRANSFERENCIA
        [StringLength(100)]
        public string? Referencia { get; set; }

        [Required]
        [StringLength(3)]
        public string EstadoPago { get; set; }
            = EstadosFinancieros.Pendiente;

        // OBSERVACIÓN
        [StringLength(250)]
        public string? Observacion { get; set; }

        public ComprobantePago? ComprobantePago { get; set; }

        // ESTADO LÓGICO
        public string Estado { get; set; } = EstadosGlobales.Activo;
    }
}