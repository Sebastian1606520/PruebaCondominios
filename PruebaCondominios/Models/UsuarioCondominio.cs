using System.ComponentModel.DataAnnotations.Schema;

namespace PruebaCondominios.Models
{
    public class UsuarioCondominio : EntidadAuditable
    {
        public int IdUsuario { get; set; }

        public int IdCondominio { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }

        [ForeignKey(nameof(IdCondominio))]
        public Condominio? Condominio { get; set; }
    }
}