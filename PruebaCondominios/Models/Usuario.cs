using System.ComponentModel.DataAnnotations;
using PruebaCondominios.Common.Constants;

namespace PruebaCondominios.Models
{
    public class Usuario : EntidadAuditable
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(3)]
        public string Estado { get; set; } = EstadosGlobales.Activo;

        public List<UsuarioRol> UsuariosRoles { get; set; } = new();

        public List<UsuarioCondominio> UsuariosCondominios { get; set; } = new();
    }
}