using System.ComponentModel.DataAnnotations;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class Rol : EntidadAuditable
    {
        [Key]
        public int IdRol { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Required]
        [StringLength(3)]
        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<UsuarioRol> UsuariosRoles { get; set; } = new();

        public List<RolPermiso> RolesPermisos { get; set; } = new();
    }
}