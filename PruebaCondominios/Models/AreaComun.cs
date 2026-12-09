using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class AreaComun : EntidadAuditable
    {
        [Key]
        public int IdAreaComun { get; set; }

        // RELACIÓN CON CONDOMINIO
        [Required]
        public int IdCondominio { get; set; }

        [ForeignKey(nameof(IdCondominio))]
        public Condominio? Condominio { get; set; }

        // RELACIÓN CON TIPO DE ÁREA COMÚN
        [Required]
        public int IdTipoAreaComun { get; set; }

        [ForeignKey(nameof(IdTipoAreaComun))]
        public TipoAreaComun? TipoAreaComun { get; set; }

        // INFORMACIÓN DEL ÁREA
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Range(0, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Tamaño { get; set; }

        // PRECIO POR HORA
        [Required]
        [Range(0, 999999.99)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioHora { get; set; }

        // ESTADO LÓGICO
        public string Estado { get; set; } = EstadosGlobales.Activo;

        // RELACIÓN CON ARRIENDOS
        public List<ArriendoAreaComun> Arriendos { get; set; } = new();
    }
}