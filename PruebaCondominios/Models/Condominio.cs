using System.ComponentModel.DataAnnotations;

namespace PruebaCondominios.Models
{
    public class Condominio : EntidadAuditable
    {
        [Key]
        public int IdCondominio { get; set; }

        [Required]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Direccion { get; set; }

        [StringLength(100)]
        public string? Ciudad { get; set; }

        [StringLength(100)]
        public string? Provincia { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(150)]
        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Ruc { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public string Estado { get; set; } = "ACT";

        public List<Bloque> Bloques { get; set; } = new ();

        public List<AreaComun> AreasComunes { get; set; } = new();

        public List<CuentaBancaria> CuentasBancarias { get; set; } = new();

        public List<ValorCuota> ValoresCuota { get; set; } = new();
    }
}