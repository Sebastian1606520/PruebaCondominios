using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaCondominios.Models
{
    public class UsuarioRol : EntidadAuditable
    {
        public int IdUsuario { get; set; }

        public int IdRol { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }

        [ForeignKey(nameof(IdRol))]
        public Rol? Rol { get; set; }
    }
}