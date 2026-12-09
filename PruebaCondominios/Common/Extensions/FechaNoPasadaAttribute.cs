using System.ComponentModel.DataAnnotations;

namespace PruebaCondominios.Common.Extensions
{
    public class FechaNoPasadaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime fecha)
            {
                if (fecha.Date < DateTime.Now.Date)
                {
                    return new ValidationResult(ErrorMessage ?? "La fecha ingresada no puede ser anterior a la fecha actual.");
                }
            }

            return ValidationResult.Success;
        }
    }
}