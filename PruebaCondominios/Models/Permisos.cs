using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class Permiso : EntidadAuditable
    {
        [Key]
        public int IdPermiso { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Etiqueta { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Url { get; set; } = "#";

        public int Orden { get; set; } = 0;

        public bool Visible { get; set; } = true;

        public int? IdPermisoPadre { get; set; }

        [ForeignKey(nameof(IdPermisoPadre))]
        public Permiso? PermisoPadre { get; set; }

        public List<Permiso> PermisosHijos { get; set; } = new();

        [StringLength(100)]
        public string? Icono { get; set; }

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Required]
        [StringLength(3)]
        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<RolPermiso> RolesPermisos { get; set; } = new();
    }
}