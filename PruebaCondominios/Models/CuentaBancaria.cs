using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class CuentaBancaria : EntidadAuditable
    {
        [Key]
        public int IdCuentaBancaria { get; set; }

        // RELACIÓN CON CONDOMINIO
        [Required(ErrorMessage = "Debe seleccionar un condominio")]
        public int IdCondominio { get; set; }

        [ForeignKey(nameof(IdCondominio))]
        [ValidateNever]
        public Condominio? Condominio { get; set; }

        // RELACIÓN CON BANCO
        [Required(ErrorMessage = "Debe seleccionar un banco")]
        public int IdBanco { get; set; }

        [ForeignKey(nameof(IdBanco))]
        [ValidateNever]
        public Banco? Banco { get; set; }

        // INFORMACIÓN DE LA CUENTA
        [Required(ErrorMessage = "El número de cuenta es obligatorio")]
        [StringLength(50)]
        public string NumeroCuenta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe especificar el tipo de cuenta")]
        [StringLength(30)]
        public string TipoCuenta { get; set; } = string.Empty;

        [StringLength(100)]
        public string? TitularCuenta { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.0, 999999999999.99, ErrorMessage = "El saldo inicial no puede ser negativo")]
        public decimal SaldoInicial { get; set; }

        // ESTADO LÓGICO
        public string Estado { get; set; } = EstadosGlobales.Activo;

        // RELACIÓN CON PAGOS
        [ValidateNever]
        public List<PagoCuota> PagosCuotas { get; set; } = new();

        // RELACIÓN CON MOVIMIENTOS
        [ValidateNever]
        public List<Movimiento> Movimientos { get; set; } = new();
    }
}