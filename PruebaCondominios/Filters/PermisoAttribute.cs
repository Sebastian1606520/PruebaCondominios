using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Models;
using System.Security.Claims;
using static System.Net.Mime.MediaTypeNames;

namespace PruebaCondominios.Filters
{
    public class PermisoAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private readonly string _nombrePermiso;

        public PermisoAttribute(string nombrePermiso)
        {
            _nombrePermiso = nombrePermiso;
        }

        public async Task OnAuthorizationAsync(
            AuthorizationFilterContext context)
        {
            var usuario = context.HttpContext.User;

            // 1. Verificar que el usuario haya iniciado sesión
            if (usuario.Identity == null ||
                !usuario.Identity.IsAuthenticated)
            {
                context.Result = new ChallengeResult();
                return;
            }

            // 2. El administrador tiene acceso a todo
            var accesoGlobal = usuario
                .FindFirst("AccesoGlobal")?.Value;

            if (accesoGlobal == "true")
            {
                return;
            }

            // 3. Obtener el ID del usuario
            var idUsuarioTexto = usuario
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idUsuarioTexto, out int idUsuario))
            {
                context.Result = new ForbidResult();
                return;
            }

            // 4. Obtener el contexto de la base de datos
            var contextDb = context.HttpContext
                .RequestServices
                .GetRequiredService<ApplicationDbContext>();

            // 5. Buscar el permiso a través del rol del usuario
            var tienePermiso = await contextDb.UsuariosRoles
                .Where(ur => ur.IdUsuario == idUsuario)
                .Join(
                    contextDb.RolesPermisos,
                    ur => ur.IdRol,
                    rp => rp.IdRol,
                    (ur, rp) => rp
                )
                .Join(
                    contextDb.Permisos,
                    rp => rp.IdPermiso,
                    p => p.IdPermiso,
                    (rp, p) => p
                )
                .AnyAsync(p =>
                    p.Nombre == _nombrePermiso &&
                    p.Estado == "ACT"
                );

            // 6. Si no tiene el permiso, se deniega el acceso
            if (!tienePermiso)
            {
                context.Result = new ForbidResult();
            }
        }
    }
}
