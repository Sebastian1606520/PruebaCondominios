using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class Cuota : EntidadAuditable
    {
        [Key]
        public int IdCuota { get; set; }

        // RELACIÓN CON DOMICILIO
        [Required]
        public int IdDomicilio { get; set; }

        [ForeignKey(nameof(IdDomicilio))]
        public Domicilios? Domicilio { get; set; }

        // RELACIÓN CON VALOR DE CUOTA
        [Required]
        public int IdValorCuota { get; set; }

        [ForeignKey(nameof(IdValorCuota))]
        public ValorCuota? ValorCuota { get; set; }

        // PERÍODO
        [Required]
        public int Anio { get; set; }

        [Required]
        [Range(1, 12)]
        public int Mes { get; set; }

        // VALOR QUE DEBE PAGAR EL DOMICILIO
        [Required]
        [Range(0.01, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Valor { get; set; }

        // SALDO PENDIENTE
        [Required]
        [Range(0, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Saldo { get; set; }

        // FECHA DE GENERACIÓN
        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaGeneracion { get; set; } = DateTime.Today;

        // ESTADO DE LA CUOTA
        [Required]
        [StringLength(20)]
        public string EstadoCuota { get; set; }
            = EstadosCuota.Pendiente;

        // ESTADO LÓGICO
        public string Estado { get; set; } = EstadosGlobales.Activo;

        // RELACIÓN CON PAGOS
        public List<PagoCuota> Pagos { get; set; } = new();
    }
}