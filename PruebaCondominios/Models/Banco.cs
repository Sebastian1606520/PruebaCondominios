using System.ComponentModel.DataAnnotations;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class Banco : EntidadAuditable
    {
        [Key]
        public int IdBanco { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Codigo { get; set; }

        // ESTADO LÓGICO
        public string Estado { get; set; } = EstadosGlobales.Activo;

        // RELACIÓN CON CUENTAS BANCARIAS
        public List<CuentaBancaria> CuentasBancarias { get; set; } = new();
    }
}