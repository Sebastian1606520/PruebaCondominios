using System.Security.Claims;

namespace PruebaCondominios.Common.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int? ObtenerIdCondominio(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst("IdCondominio");

            if (claim == null)
                return null;

            if (int.TryParse(claim.Value, out int idCondominio))
                return idCondominio;

            return null;
        }

        public static bool TieneAccesoGlobal(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst("AccesoGlobal");

            return claim?.Value == "true";
        }
    }
}