using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaCondominios.Models
{
    public class RolPermiso : EntidadAuditable
    {
        public int IdRol { get; set; }

        public int IdPermiso { get; set; }

        [ForeignKey(nameof(IdRol))]
        public Rol? Rol { get; set; }

        [ForeignKey(nameof(IdPermiso))]
        public Permiso? Permiso { get; set; }
    }
}