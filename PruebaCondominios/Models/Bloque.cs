using PruebaCondominios.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace PruebaCondominios.Models
{
    public class Bloque : EntidadAuditable
    {
        [Key]
        public int IdBloque { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Required]
        [Range(1, 100)]
        public int NumeroPisos { get; set; }

        [Range(1, 1000)]
        public int? NumeroDepartamentos { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        [StringLength(3)]
        public string Estado { get; set; } = EstadosGlobales.Activo;

        // Clave foránea hacia Condominio
        [Required]
        public int IdCondominio { get; set; }

        // Relación con Condominio
        public Condominio? Condominio { get; set; } = null!;

        public List<Domicilios>? Domicilios { get; set; } = new();
    }
}

