using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

namespace PruebaCondominios.Utilitarios
{
    public static class InicializadorDatos
    {
        public static async Task InicializarAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();

            // 1. Crea la base de datos si no existe y aplica migraciones pendientes
            await context.Database.MigrateAsync();

            // 2. Crear el rol "Administrador" si no existe
            var rolAdmin = await context.Roles
                .FirstOrDefaultAsync(r => r.Nombre == "Administrador");

            if (rolAdmin == null)
            {
                rolAdmin = new Rol
                {
                    Nombre = "Administrador",
                    Descripcion = "Acceso total a todos los módulos del sistema",
                    Estado = EstadosGlobales.Activo
                };
                context.Roles.Add(rolAdmin);
                await context.SaveChangesAsync();
            }

            // 3. Sembrar permisos base si la tabla Permisos está vacía
            // Agrega aquí los módulos de tu sistema (Nombre debe coincidir con [Permiso("...")])
            var permisosBase = new List<Permiso>
            {
                // Ejemplo:
                // new Permiso { Nombre = "Condominios", Etiqueta = "Condominios", Url = "/Condominios", Orden = 1, Visible = true, Icono = "bi bi-building", Estado = EstadosGlobales.Activo }
            };

            foreach (var p in permisosBase)
            {
                bool existePermiso = await context.Permisos
                    .AnyAsync(x => x.Nombre == p.Nombre || x.Url == p.Url);

                if (!existePermiso)
                {
                    context.Permisos.Add(p);
                }
            }
            await context.SaveChangesAsync();

            // 4. Vincular todos los permisos activos al rol "Administrador"
            var permisos = await context.Permisos.ToListAsync();
            foreach (var permiso in permisos)
            {
                bool yaAsignado = await context.RolesPermisos
                    .AnyAsync(rp => rp.IdRol == rolAdmin.IdRol && rp.IdPermiso == permiso.IdPermiso);

                if (!yaAsignado)
                {
                    context.RolesPermisos.Add(new RolPermiso
                    {
                        IdRol = rolAdmin.IdRol,
                        IdPermiso = permiso.IdPermiso
                    });
                }
            }
            await context.SaveChangesAsync();

            // 5. Crear el usuario "admin_condominio" con clave "1234" si no existe
            var usuarioAdmin = await context.Usuarios
                .FirstOrDefaultAsync(u => u.Username == "admin_condominio");

            if (usuarioAdmin == null)
            {
                usuarioAdmin = new Usuario
                {
                    Username = "admin_condominio",
                    Nombre = "Administrador",
                    Email = "admin_condominio@condominios.local",
                    Estado = EstadosGlobales.Activo
                };

                var passwordHasher = new PasswordHasher<Usuario>();
                usuarioAdmin.PasswordHash = passwordHasher.HashPassword(usuarioAdmin, "1234");

                context.Usuarios.Add(usuarioAdmin);
                await context.SaveChangesAsync();
            }

            // 6. Asignar el rol "Administrador" a "admin2" en UsuariosRoles
            bool tieneRol = await context.UsuariosRoles
                .AnyAsync(ur => ur.IdUsuario == usuarioAdmin.IdUsuario && ur.IdRol == rolAdmin.IdRol);

            if (!tieneRol)
            {
                context.UsuariosRoles.Add(new UsuarioRol
                {
                    IdUsuario = usuarioAdmin.IdUsuario,
                    IdRol = rolAdmin.IdRol
                });
                await context.SaveChangesAsync();
            }
        }
    }
}