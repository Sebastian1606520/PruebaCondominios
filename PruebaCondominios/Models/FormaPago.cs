using System.ComponentModel.DataAnnotations;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class FormaPago : EntidadAuditable
    {
        [Key]
        public int IdFormaPago { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<PagoCuota> PagosCuotas { get; set; } = new();
    }
}