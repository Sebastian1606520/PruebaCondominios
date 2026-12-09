using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Models;

namespace PruebaCondominios.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public UsuariosController(
            ApplicationDbContext context,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // ============================================================
        // INDEX
        // ============================================================
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.UsuariosRoles)
                    .ThenInclude(ur => ur.Rol)
                .Include(u => u.UsuariosCondominios)
                    .ThenInclude(uc => uc.Condominio)
                .Where(u => u.Estado == EstadosGlobales.Activo)
                .OrderBy(u => u.Username)
                .ToListAsync();

            return View(usuarios);
        }

        // ============================================================
        // DETAILS
        // ============================================================
        public async Task<IActionResult> Details(int? idusuario)
        {
            if (idusuario == null)
                return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.UsuariosRoles)
                    .ThenInclude(ur => ur.Rol)
                .Include(u => u.UsuariosCondominios)
                    .ThenInclude(uc => uc.Condominio)
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == idusuario &&
                    u.Estado == EstadosGlobales.Activo);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // ============================================================
        // CREATE - GET
        // ============================================================
        public async Task<IActionResult> Create()
        {
            await CargarDatosFormulario();

            return View();
        }

        // ============================================================
        // CREATE - POST
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Usuario usuario,
            string Password,
            string ConfirmPassword,
            int? IdRol,
            int[] IdCondominios)
        {
            // --------------------------------------------------------
            // Quitar campos automáticos del ModelState
            // --------------------------------------------------------
            ModelState.Remove(nameof(Usuario.PasswordHash));
            ModelState.Remove(nameof(Usuario.Estado));

            ModelState.Remove(nameof(Usuario.FechaCreacion));
            ModelState.Remove(nameof(Usuario.IdUsuarioCreacion));
            ModelState.Remove(nameof(Usuario.NombreUsuarioCreacion));

            ModelState.Remove(nameof(Usuario.FechaModificacion));
            ModelState.Remove(nameof(Usuario.IdUsuarioModificacion));
            ModelState.Remove(nameof(Usuario.NombreUsuarioModificacion));

            ModelState.Remove(nameof(Usuario.FechaEliminacion));
            ModelState.Remove(nameof(Usuario.IdUsuarioEliminacion));
            ModelState.Remove(nameof(Usuario.NombreUsuarioEliminacion));

            ModelState.Remove(nameof(Usuario.MensajeAuditoria));

            // --------------------------------------------------------
            // Validar contraseña
            // --------------------------------------------------------
            if (string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError(
                    "Password",
                    "La contraseña es obligatoria.");
            }
            else if (Password.Length < 6)
            {
                ModelState.AddModelError(
                    "Password",
                    "La contraseña debe tener al menos 6 caracteres.");
            }

            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError(
                    "ConfirmPassword",
                    "Las contraseñas no coinciden.");
            }

            // --------------------------------------------------------
            // Validar rol
            // --------------------------------------------------------
            Rol? rolSeleccionado = null;

            if (!IdRol.HasValue)
            {
                ModelState.AddModelError(
                    "IdRol",
                    "Debe seleccionar un rol.");
            }
            else
            {
                rolSeleccionado = await _context.Roles
                    .FirstOrDefaultAsync(r =>
                        r.IdRol == IdRol.Value &&
                        r.Estado == EstadosGlobales.Activo);

                if (rolSeleccionado == null)
                {
                    ModelState.AddModelError(
                        "IdRol",
                        "El rol seleccionado no es válido.");
                }
            }

            // --------------------------------------------------------
            // Validar Username
            // --------------------------------------------------------
            if (!string.IsNullOrWhiteSpace(usuario.Username))
            {
                bool usernameExiste = await _context.Usuarios
                    .AnyAsync(u =>
                        u.Username == usuario.Username &&
                        u.Estado == EstadosGlobales.Activo);

                if (usernameExiste)
                {
                    ModelState.AddModelError(
                        "Username",
                        "El nombre de usuario ya existe.");
                }
            }

            // --------------------------------------------------------
            // Validar Email
            // --------------------------------------------------------
            if (!string.IsNullOrWhiteSpace(usuario.Email))
            {
                bool emailExiste = await _context.Usuarios
                    .AnyAsync(u =>
                        u.Email == usuario.Email &&
                        u.Estado == EstadosGlobales.Activo);

                if (emailExiste)
                {
                    ModelState.AddModelError(
                        "Email",
                        "El correo electrónico ya está registrado.");
                }
            }

            // --------------------------------------------------------
            // Validar condominios
            //
            // Administrador:
            //     acceso global, no necesita condominios.
            //
            // Otros roles:
            //     deben tener al menos un condominio.
            // --------------------------------------------------------
            bool esAdministrador =
                rolSeleccionado != null &&
                rolSeleccionado.Nombre.Equals(
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase);

            IdCondominios ??= Array.Empty<int>();

            if (!esAdministrador && IdCondominios.Length == 0)
            {
                ModelState.AddModelError(
                    "IdCondominios",
                    "Debe seleccionar al menos un condominio.");
            }

            // --------------------------------------------------------
            // Validar que los condominios realmente existan y estén
            // activos
            // --------------------------------------------------------
            List<Condominio> condominiosSeleccionados = new();

            if (IdCondominios.Length > 0)
            {
                condominiosSeleccionados = await _context.Condominios
                    .Where(c =>
                        IdCondominios.Contains(c.IdCondominio) &&
                        c.Estado == EstadosGlobales.Activo)
                    .ToListAsync();

                if (condominiosSeleccionados.Count != IdCondominios.Distinct().Count())
                {
                    ModelState.AddModelError(
                        "IdCondominios",
                        "Uno o más condominios seleccionados no son válidos.");
                }
            }

            // --------------------------------------------------------
            // Si hay errores, regresar a la vista
            // --------------------------------------------------------
            if (!ModelState.IsValid)
            {
                await CargarDatosFormulario();

                ViewBag.IdRolSeleccionado = IdRol;
                ViewBag.IdCondominiosSeleccionados = IdCondominios;

                return View(usuario);
            }

            // --------------------------------------------------------
            // Datos del usuario que está realizando la creación
            // --------------------------------------------------------
            int? idUsuarioActual = ObtenerIdUsuarioActual();
            string? nombreUsuarioActual = ObtenerNombreUsuarioActual();

            // --------------------------------------------------------
            // Crear usuario
            // --------------------------------------------------------
            usuario.PasswordHash =
                _passwordHasher.HashPassword(usuario, Password);

            usuario.Estado = EstadosGlobales.Activo;

            usuario.FechaCreacion = DateTime.Now;
            usuario.IdUsuarioCreacion = idUsuarioActual;
            usuario.NombreUsuarioCreacion = nombreUsuarioActual;

            usuario.MensajeAuditoria =
                $"Creación del usuario '{usuario.Username}'.";

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            // --------------------------------------------------------
            // Crear relación Usuario -> Rol
            // --------------------------------------------------------
            var usuarioRol = new UsuarioRol
            {
                IdUsuario = usuario.IdUsuario,
                IdRol = IdRol!.Value,

                FechaCreacion = DateTime.Now,
                IdUsuarioCreacion = idUsuarioActual,
                NombreUsuarioCreacion = nombreUsuarioActual,

                MensajeAuditoria =
                    $"Asignación del rol '{rolSeleccionado!.Nombre}' " +
                    $"al usuario '{usuario.Username}'."
            };

            _context.UsuariosRoles.Add(usuarioRol);

            // --------------------------------------------------------
            // Crear relaciones Usuario -> Condominios
            //
            // IMPORTANTE:
            // Si es Administrador NO creamos registros aquí.
            // El Administrador tendrá acceso global por su rol.
            // --------------------------------------------------------
            if (!esAdministrador)
            {
                foreach (var condominio in condominiosSeleccionados)
                {
                    var usuarioCondominio = new UsuarioCondominio
                    {
                        IdUsuario = usuario.IdUsuario,
                        IdCondominio = condominio.IdCondominio,

                        FechaCreacion = DateTime.Now,
                        IdUsuarioCreacion = idUsuarioActual,
                        NombreUsuarioCreacion = nombreUsuarioActual,

                        MensajeAuditoria =
                            $"Asignación del usuario '{usuario.Username}' " +
                            $"al condominio '{condominio.Nombre}'."
                    };

                    _context.UsuariosCondominios.Add(usuarioCondominio);
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // EDIT - GET
        // ============================================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.UsuariosRoles)
                .Include(u => u.UsuariosCondominios)
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    u.Estado == EstadosGlobales.Activo);

            if (usuario == null)
                return NotFound();

            var rolActual = usuario.UsuariosRoles.FirstOrDefault();

            ViewBag.IdRolActual = rolActual?.IdRol;

            ViewBag.IdCondominiosActuales =
                usuario.UsuariosCondominios
                    .Select(uc => uc.IdCondominio)
                    .ToList();

            await CargarDatosFormulario();

            return View(usuario);
        }

        // ============================================================
        // EDIT - POST
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Usuario usuario,
            int? IdRol,
            int[] IdCondominios)
        {
            if (id != usuario.IdUsuario)
                return NotFound();

            // --------------------------------------------------------
            // Quitar campos automáticos
            // --------------------------------------------------------
            ModelState.Remove(nameof(Usuario.PasswordHash));
            ModelState.Remove(nameof(Usuario.Estado));

            ModelState.Remove(nameof(Usuario.FechaCreacion));
            ModelState.Remove(nameof(Usuario.IdUsuarioCreacion));
            ModelState.Remove(nameof(Usuario.NombreUsuarioCreacion));

            ModelState.Remove(nameof(Usuario.FechaModificacion));
            ModelState.Remove(nameof(Usuario.IdUsuarioModificacion));
            ModelState.Remove(nameof(Usuario.NombreUsuarioModificacion));

            ModelState.Remove(nameof(Usuario.FechaEliminacion));
            ModelState.Remove(nameof(Usuario.IdUsuarioEliminacion));
            ModelState.Remove(nameof(Usuario.NombreUsuarioEliminacion));

            ModelState.Remove(nameof(Usuario.MensajeAuditoria));

            // --------------------------------------------------------
            // Buscar usuario existente
            // --------------------------------------------------------
            var usuarioExistente = await _context.Usuarios
                .Include(u => u.UsuariosRoles)
                .Include(u => u.UsuariosCondominios)
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == id &&
                    u.Estado == EstadosGlobales.Activo);

            if (usuarioExistente == null)
                return NotFound();

            // --------------------------------------------------------
            // Validar rol
            // --------------------------------------------------------
            Rol? rolSeleccionado = null;

            if (!IdRol.HasValue)
            {
                ModelState.AddModelError(
                    "IdRol",
                    "Debe seleccionar un rol.");
            }
            else
            {
                rolSeleccionado = await _context.Roles
                    .FirstOrDefaultAsync(r =>
                        r.IdRol == IdRol.Value &&
                        r.Estado == EstadosGlobales.Activo);

                if (rolSeleccionado == null)
                {
                    ModelState.AddModelError(
                        "IdRol",
                        "El rol seleccionado no es válido.");
                }
            }

            // --------------------------------------------------------
            // Validar username duplicado
            // --------------------------------------------------------
            bool usernameExiste = await _context.Usuarios
                .AnyAsync(u =>
                    u.Username == usuario.Username &&
                    u.IdUsuario != id &&
                    u.Estado == EstadosGlobales.Activo);

            if (usernameExiste)
            {
                ModelState.AddModelError(
                    "Username",
                    "El nombre de usuario ya existe.");
            }

            // --------------------------------------------------------
            // Validar email duplicado
            // --------------------------------------------------------
            bool emailExiste = await _context.Usuarios
                .AnyAsync(u =>
                    u.Email == usuario.Email &&
                    u.IdUsuario != id &&
                    u.Estado == EstadosGlobales.Activo);

            if (emailExiste)
            {
                ModelState.AddModelError(
                    "Email",
                    "El correo electrónico ya está registrado.");
            }

            // --------------------------------------------------------
            // Validar condominios
            // --------------------------------------------------------
            bool esAdministrador =
                rolSeleccionado != null &&
                rolSeleccionado.Nombre.Equals(
                    "Administrador",
                    StringComparison.OrdinalIgnoreCase);

            IdCondominios ??= Array.Empty<int>();

            if (!esAdministrador && IdCondominios.Length == 0)
            {
                ModelState.AddModelError(
                    "IdCondominios",
                    "Debe seleccionar al menos un condominio.");
            }

            List<Condominio> condominiosSeleccionados = new();

            if (IdCondominios.Length > 0)
            {
                condominiosSeleccionados = await _context.Condominios
                    .Where(c =>
                        IdCondominios.Contains(c.IdCondominio) &&
                        c.Estado == EstadosGlobales.Activo)
                    .ToListAsync();

                if (condominiosSeleccionados.Count != IdCondominios.Distinct().Count())
                {
                    ModelState.AddModelError(
                        "IdCondominios",
                        "Uno o más condominios seleccionados no son válidos.");
                }
            }

            // --------------------------------------------------------
            // Si existen errores
            // --------------------------------------------------------
            if (!ModelState.IsValid)
            {
                await CargarDatosFormulario();

                ViewBag.IdRolActual = IdRol;
                ViewBag.IdCondominiosActuales = IdCondominios;

                return View(usuario);
            }

            // --------------------------------------------------------
            // Datos del usuario actual
            // --------------------------------------------------------
            int? idUsuarioActual = ObtenerIdUsuarioActual();
            string? nombreUsuarioActual = ObtenerNombreUsuarioActual();

            // --------------------------------------------------------
            // Actualizar datos básicos
            // --------------------------------------------------------
            usuarioExistente.Username = usuario.Username;
            usuarioExistente.Nombre = usuario.Nombre;
            usuarioExistente.Email = usuario.Email;

            usuarioExistente.FechaModificacion = DateTime.Now;
            usuarioExistente.IdUsuarioModificacion = idUsuarioActual;
            usuarioExistente.NombreUsuarioModificacion = nombreUsuarioActual;

            usuarioExistente.MensajeAuditoria =
                $"Modificación del usuario '{usuarioExistente.Username}'.";

            // --------------------------------------------------------
            // Actualizar rol
            // --------------------------------------------------------
            var rolActual = usuarioExistente.UsuariosRoles.FirstOrDefault();

            if (rolActual != null && rolActual.IdRol != IdRol!.Value)
            {
                _context.UsuariosRoles.Remove(rolActual);

                var nuevoUsuarioRol = new UsuarioRol
                {
                    IdUsuario = usuarioExistente.IdUsuario,
                    IdRol = IdRol.Value,

                    FechaCreacion = DateTime.Now,
                    IdUsuarioCreacion = idUsuarioActual,
                    NombreUsuarioCreacion = nombreUsuarioActual,

                    MensajeAuditoria =
                        $"Cambio de rol del usuario " +
                        $"'{usuarioExistente.Username}' " +
                        $"al rol '{rolSeleccionado!.Nombre}'."
                };

                _context.UsuariosRoles.Add(nuevoUsuarioRol);
            }
            else if (rolActual == null)
            {
                var nuevoUsuarioRol = new UsuarioRol
                {
                    IdUsuario = usuarioExistente.IdUsuario,
                    IdRol = IdRol.Value,

                    FechaCreacion = DateTime.Now,
                    IdUsuarioCreacion = idUsuarioActual,
                    NombreUsuarioCreacion = nombreUsuarioActual,

                    MensajeAuditoria =
                        $"Asignación del rol '{rolSeleccionado!.Nombre}' " +
                        $"al usuario '{usuarioExistente.Username}'."
                };

                _context.UsuariosRoles.Add(nuevoUsuarioRol);
            }

            // --------------------------------------------------------
            // Actualizar condominios
            //
            // Primero eliminamos las relaciones actuales.
            // Luego agregamos las seleccionadas.
            //
            // Administrador:
            // no tendrá relaciones porque tiene acceso global.
            // --------------------------------------------------------
            var condominiosActuales =
                await _context.UsuariosCondominios
                    .Where(uc => uc.IdUsuario == usuarioExistente.IdUsuario)
                    .ToListAsync();

            if (condominiosActuales.Count > 0)
            {
                _context.UsuariosCondominios.RemoveRange(condominiosActuales);
            }

            if (!esAdministrador)
            {
                foreach (var condominio in condominiosSeleccionados)
                {
                    var usuarioCondominio = new UsuarioCondominio
                    {
                        IdUsuario = usuarioExistente.IdUsuario,
                        IdCondominio = condominio.IdCondominio,

                        FechaCreacion = DateTime.Now,
                        IdUsuarioCreacion = idUsuarioActual,
                        NombreUsuarioCreacion = nombreUsuarioActual,

                        MensajeAuditoria =
                            $"Asignación del usuario '{usuarioExistente.Username}' " +
                            $"al condominio '{condominio.Nombre}'."
                    };

                    _context.UsuariosCondominios.Add(usuarioCondominio);
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // DELETE - GET
        // ============================================================
        public async Task<IActionResult> Delete(int? idusuario)
        {
            if (idusuario == null)
                return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.UsuariosRoles)
                    .ThenInclude(ur => ur.Rol)
                .Include(u => u.UsuariosCondominios)
                    .ThenInclude(uc => uc.Condominio)
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == idusuario &&
                    u.Estado == EstadosGlobales.Activo);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // ============================================================
        // DELETE - POST
        // ============================================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? idusuario)
        {
            if (idusuario == null)
                return NotFound();

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.IdUsuario == idusuario &&
                    u.Estado == EstadosGlobales.Activo);

            if (usuario == null)
                return NotFound();

            int? idUsuarioActual = ObtenerIdUsuarioActual();
            string? nombreUsuarioActual = ObtenerNombreUsuarioActual();

            usuario.Estado = EstadosGlobales.Inactivo;

            usuario.FechaEliminacion = DateTime.Now;
            usuario.IdUsuarioEliminacion = idUsuarioActual;
            usuario.NombreUsuarioEliminacion = nombreUsuarioActual;

            usuario.MensajeAuditoria =
                $"Desactivación del usuario '{usuario.Username}'.";

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // CARGAR DATOS PARA LOS FORMULARIOS
        // ============================================================
        private async Task CargarDatosFormulario()
        {
            ViewBag.Roles = await _context.Roles
                .Where(r => r.Estado == EstadosGlobales.Activo)
                .OrderBy(r => r.Nombre)
                .ToListAsync();

            ViewBag.Condominios = await _context.Condominios
                .Where(c => c.Estado == EstadosGlobales.Activo)
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        // ============================================================
        // OBTENER ID DEL USUARIO ACTUAL
        // ============================================================
        private int? ObtenerIdUsuarioActual()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                return null;

            if (int.TryParse(claim.Value, out int id))
                return id;

            return null;
        }

        // ============================================================
        // OBTENER NOMBRE DEL USUARIO ACTUAL
        // ============================================================
        private string? ObtenerNombreUsuarioActual()
        {
            return User.FindFirst("NombreUsuario")?.Value
                   ?? User.Identity?.Name;
        }
    }
}