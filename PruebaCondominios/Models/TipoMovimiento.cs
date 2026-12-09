using System.ComponentModel.DataAnnotations;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class TipoMovimiento : EntidadAuditable
    {
        [Key]
        public int IdTipoMovimiento { get; set; }

        [Required]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(3)]
        public string Naturaleza { get; set; } = EstadosFinancieros.Ingreso;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<Movimiento> Movimientos { get; set; } = new();
    }
}