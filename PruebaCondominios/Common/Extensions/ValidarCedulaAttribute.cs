using System.ComponentModel.DataAnnotations;

namespace PruebaCondominios.Common.Extensions
{
    public class ValidarCedulaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success; // Se delega el control de presencia a [Required]
            }

            string cedula = value.ToString()!.Trim();

            if (cedula.Length != 10 || !long.TryParse(cedula, out _))
            {
                return new ValidationResult("La cédula debe contener exactamente 10 dígitos numéricos.");
            }

            int provincia = int.Parse(cedula.Substring(0, 2));
            if (provincia < 1 || (provincia > 24 && provincia != 30))
            {
                return new ValidationResult("El código de provincia en la cédula no es válido.");
            }

            int tercerDigito = int.Parse(cedula.Substring(2, 1));
            if (tercerDigito >= 6)
            {
                return new ValidationResult("El tercer dígito de la cédula no es válido para personas naturales.");
            }

            int[] coeficientes = { 2, 1, 2, 1, 2, 1, 2, 1, 2 };
            int suma = 0;

            for (int i = 0; i < 9; i++)
            {
                int digito = int.Parse(cedula[i].ToString()) * coeficientes[i];
                suma += (digito >= 10) ? (digito - 9) : digito;
            }

            int digitoVerificador = int.Parse(cedula[9].ToString());
            int decenaSuperior = ((suma + 9) / 10) * 10;
            int resultado = decenaSuperior - suma;

            if (resultado == 10) resultado = 0;

            if (resultado != digitoVerificador)
            {
                return new ValidationResult("La cédula ingresada no es una cédula ecuatoriana válida.");
            }

            return ValidationResult.Success;
        }
    }
}