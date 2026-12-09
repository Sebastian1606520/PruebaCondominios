using PruebaCondominios.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace PruebaCondominios.Models
{
    public class TipoDomicilio : EntidadAuditable
    {
        [Key]
        public int IdTipoDomicilio { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Descripcion { get; set; }

        public string Estado { get; set; } = EstadosGlobales.Activo;

        // Relación: un tipo de domicilio puede tener muchos domicilios
        public List<Domicilios> Domicilios { get; set; } = new();
    }
}