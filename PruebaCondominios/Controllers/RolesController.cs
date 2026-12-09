using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Models;
using System.Security.Claims;

namespace PruebaCondominios.Controllers
{
    public class RolesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RolesController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================================================
        // INDEX
        // =========================================================
        // Solo muestra roles activos
        public async Task<IActionResult> Index()
        {
            var roles = await _context.Roles
                .Include(r => r.UsuariosRoles)
                .Include(r => r.RolesPermisos)
                .Where(r => r.Estado == EstadosGlobales.Activo)
                .OrderBy(r => r.Nombre)
                .ToListAsync();

            return View(roles);
        }


        // =========================================================
        // DETAILS
        // =========================================================
        public async Task<IActionResult> Details(int? idrol)
        {
            if (idrol == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles
                .Include(r => r.UsuariosRoles)
                .Include(r => r.RolesPermisos)
                .FirstOrDefaultAsync(r =>
                    r.IdRol == idrol &&
                    r.Estado == EstadosGlobales.Activo);

            if (rol == null)
            {
                return NotFound();
            }

            return View(rol);
        }


        // =========================================================
        // CREATE - GET
        // =========================================================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        // =========================================================
        // CREATE - POST
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,Descripcion")]
            Rol rol)
        {
            // =====================================================
            // CAMPOS CONTROLADOS POR EL SISTEMA
            // =====================================================

            ModelState.Remove(nameof(Rol.Estado));
            ModelState.Remove(nameof(Rol.FechaCreacion));
            ModelState.Remove(nameof(Rol.IdUsuarioCreacion));
            ModelState.Remove(nameof(Rol.NombreUsuarioCreacion));
            ModelState.Remove(nameof(Rol.FechaModificacion));
            ModelState.Remove(nameof(Rol.IdUsuarioModificacion));
            ModelState.Remove(nameof(Rol.NombreUsuarioModificacion));
            ModelState.Remove(nameof(Rol.FechaEliminacion));
            ModelState.Remove(nameof(Rol.IdUsuarioEliminacion));
            ModelState.Remove(nameof(Rol.NombreUsuarioEliminacion));
            ModelState.Remove(nameof(Rol.MensajeAuditoria));

            if (!ModelState.IsValid)
            {
                return View(rol);
            }

            // =====================================================
            // VERIFICAR NOMBRE DUPLICADO
            // =====================================================

            var nombreExiste = await _context.Roles
                .AnyAsync(r =>
                    r.Nombre == rol.Nombre &&
                    r.Estado == EstadosGlobales.Activo);

            if (nombreExiste)
            {
                ModelState.AddModelError(
                    "Nombre",
                    "Ya existe un rol activo con ese nombre.");

                return View(rol);
            }

            // =====================================================
            // DATOS AUTOMÁTICOS
            // =====================================================

            rol.Estado = EstadosGlobales.Activo;

            rol.FechaCreacion = DateTime.Now;

            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var nombreUsuario = User.FindFirstValue(
                ClaimTypes.Name);

            if (int.TryParse(usuarioId, out int idUsuario))
            {
                rol.IdUsuarioCreacion = idUsuario;
            }

            rol.NombreUsuarioCreacion = nombreUsuario;

            rol.MensajeAuditoria =
                $"Creación del rol '{rol.Nombre}'.";

            // =====================================================
            // GUARDAR
            // =====================================================

            _context.Roles.Add(rol);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // =========================================================
        // EDIT - GET
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Edit(int? idrol)
        {
            if (idrol == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.IdRol == idrol &&
                    r.Estado == EstadosGlobales.Activo);

            if (rol == null)
            {
                return NotFound();
            }

            return View(rol);
        }


        // =========================================================
        // EDIT - POST
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int idrol,
            [Bind("IdRol,Nombre,Descripcion")]
            Rol datosRol)
        {
            if (idrol != datosRol.IdRol)
            {
                return NotFound();
            }

            // =====================================================
            // CAMPOS CONTROLADOS POR EL SISTEMA
            // =====================================================

            ModelState.Remove(nameof(Rol.Estado));
            ModelState.Remove(nameof(Rol.FechaCreacion));
            ModelState.Remove(nameof(Rol.IdUsuarioCreacion));
            ModelState.Remove(nameof(Rol.NombreUsuarioCreacion));
            ModelState.Remove(nameof(Rol.FechaModificacion));
            ModelState.Remove(nameof(Rol.IdUsuarioModificacion));
            ModelState.Remove(nameof(Rol.NombreUsuarioModificacion));
            ModelState.Remove(nameof(Rol.FechaEliminacion));
            ModelState.Remove(nameof(Rol.IdUsuarioEliminacion));
            ModelState.Remove(nameof(Rol.NombreUsuarioEliminacion));
            ModelState.Remove(nameof(Rol.MensajeAuditoria));

            if (!ModelState.IsValid)
            {
                return View(datosRol);
            }

            // =====================================================
            // BUSCAR REGISTRO REAL
            // =====================================================

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.IdRol == idrol &&
                    r.Estado == EstadosGlobales.Activo);

            if (rol == null)
            {
                return NotFound();
            }

            // =====================================================
            // VERIFICAR NOMBRE DUPLICADO
            // =====================================================

            var nombreExiste = await _context.Roles
                .AnyAsync(r =>
                    r.IdRol != idrol &&
                    r.Nombre == datosRol.Nombre &&
                    r.Estado == EstadosGlobales.Activo);

            if (nombreExiste)
            {
                ModelState.AddModelError(
                    "Nombre",
                    "Ya existe otro rol activo con ese nombre.");

                return View(datosRol);
            }

            // =====================================================
            // ACTUALIZAR
            // =====================================================

            rol.Nombre = datosRol.Nombre;

            rol.Descripcion = datosRol.Descripcion;

            // =====================================================
            // AUDITORÍA
            // =====================================================

            rol.FechaModificacion = DateTime.Now;

            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var nombreUsuario = User.FindFirstValue(
                ClaimTypes.Name);

            if (int.TryParse(usuarioId, out int idUsuario))
            {
                rol.IdUsuarioModificacion = idUsuario;
            }

            rol.NombreUsuarioModificacion = nombreUsuario;

            rol.MensajeAuditoria =
                $"Modificación del rol '{rol.Nombre}'.";

            // =====================================================
            // GUARDAR
            // =====================================================

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // =========================================================
        // DELETE - GET
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Delete(int? idrol)
        {
            if (idrol == null)
            {
                return NotFound();
            }

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.IdRol == idrol &&
                    r.Estado == EstadosGlobales.Activo);

            if (rol == null)
            {
                return NotFound();
            }

            return View(rol);
        }


        // =========================================================
        // DELETE - POST
        // =========================================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int idrol)
        {
            // =====================================================
            // BUSCAR ROL ACTIVO
            // =====================================================

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.IdRol == idrol &&
                    r.Estado == EstadosGlobales.Activo);

            if (rol == null)
            {
                return NotFound();
            }

            // =====================================================
            // ELIMINACIÓN LÓGICA
            // =====================================================

            rol.Estado = EstadosGlobales.Inactivo;

            // =====================================================
            // AUDITORÍA
            // =====================================================

            rol.FechaEliminacion = DateTime.Now;

            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var nombreUsuario = User.FindFirstValue(
                ClaimTypes.Name);

            if (int.TryParse(usuarioId, out int idUsuario))
            {
                rol.IdUsuarioEliminacion = idUsuario;
            }

            rol.NombreUsuarioEliminacion = nombreUsuario;

            rol.MensajeAuditoria =
                $"Desactivación del rol '{rol.Nombre}'.";

            // =====================================================
            // GUARDAR
            // =====================================================

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // =========================================================
        // ASIGNAR PERMISOS - GET
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> AsignarPermisos(int? idrol)
        {
            if (idrol == null)
            {
                return NotFound();
            }

            // =====================================================
            // BUSCAR ROL
            // =====================================================

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.IdRol == idrol &&
                    r.Estado == EstadosGlobales.Activo);

            if (rol == null)
            {
                return NotFound();
            }

            // =====================================================
            // PERMISOS PADRE
            // =====================================================

            var permisosPadre = await _context.Permisos
                .Where(p =>
                    p.Estado == EstadosGlobales.Activo &&
                    p.IdPermisoPadre == null)
                .OrderBy(p => p.Orden)
                .ThenBy(p => p.Nombre)
                .ToListAsync();

            // =====================================================
            // PERMISOS HIJOS
            // =====================================================

            var permisosHijos = await _context.Permisos
                .Where(p =>
                    p.Estado == EstadosGlobales.Activo &&
                    p.IdPermisoPadre != null)
                .OrderBy(p => p.IdPermisoPadre)
                .ThenBy(p => p.Orden)
                .ThenBy(p => p.Nombre)
                .ToListAsync();

            // =====================================================
            // PERMISOS YA ASIGNADOS
            // =====================================================

            var permisosAsignados = await _context.RolesPermisos
                .Where(rp => rp.IdRol == idrol)
                .Select(rp => rp.IdPermiso)
                .ToListAsync();

            // =====================================================
            // ENVIAR A LA VISTA
            // =====================================================

            ViewBag.PermisosPadre = permisosPadre;

            ViewBag.PermisosHijos = permisosHijos;

            ViewBag.PermisosAsignados = permisosAsignados;

            return View(rol);
        }


        // =========================================================
        // ASIGNAR PERMISOS - POST
        // =========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsignarPermisos(
            int idrol,
            List<int>? permisosSeleccionados)
        {
            // =====================================================
            // BUSCAR ROL
            // =====================================================

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r =>
                    r.IdRol == idrol &&
                    r.Estado == EstadosGlobales.Activo);

            if (rol == null)
            {
                return NotFound();
            }

            // =====================================================
            // SI NO HAY PERMISOS SELECCIONADOS
            // =====================================================

            permisosSeleccionados ??= new List<int>();

            // =====================================================
            // OBTENER PERMISOS VÁLIDOS
            // =====================================================

            var permisosValidos = await _context.Permisos
                .Where(p =>
                    p.Estado == EstadosGlobales.Activo &&
                    permisosSeleccionados.Contains(p.IdPermiso))
                .ToListAsync();

            // =====================================================
            // CREAR CONJUNTO DE PERMISOS
            // =====================================================

            var idsPermisos = permisosValidos
                .Select(p => p.IdPermiso)
                .ToHashSet();

            // =====================================================
            // AGREGAR AUTOMÁTICAMENTE LOS PERMISOS PADRE
            // =====================================================

            foreach (var permiso in permisosValidos)
            {
                if (permiso.IdPermisoPadre.HasValue)
                {
                    idsPermisos.Add(
                        permiso.IdPermisoPadre.Value);
                }
            }

            // =====================================================
            // ASIGNACIONES ACTUALES
            // =====================================================

            var asignacionesActuales =
                await _context.RolesPermisos
                    .Where(rp => rp.IdRol == idrol)
                    .ToListAsync();

            // =====================================================
            // ELIMINAR LOS DESMARCADOS
            // =====================================================

            var asignacionesEliminar =
                asignacionesActuales
                    .Where(rp =>
                        !idsPermisos.Contains(rp.IdPermiso))
                    .ToList();

            if (asignacionesEliminar.Any())
            {
                _context.RolesPermisos.RemoveRange(
                    asignacionesEliminar);
            }

            // =====================================================
            // PERMISOS QUE YA EXISTEN
            // =====================================================

            var idsActuales = asignacionesActuales
                .Select(rp => rp.IdPermiso)
                .ToHashSet();

            // =====================================================
            // USUARIO ACTUAL
            // =====================================================

            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var nombreUsuario = User.FindFirstValue(
                ClaimTypes.Name);

            int? idUsuario = null;

            if (int.TryParse(usuarioId, out int id))
            {
                idUsuario = id;
            }

            // =====================================================
            // AGREGAR NUEVOS PERMISOS
            // =====================================================

            foreach (var idPermiso in idsPermisos)
            {
                if (!idsActuales.Contains(idPermiso))
                {
                    var rolPermiso = new RolPermiso
                    {
                        IdRol = idrol,

                        IdPermiso = idPermiso,

                        FechaCreacion = DateTime.Now,

                        IdUsuarioCreacion = idUsuario,

                        NombreUsuarioCreacion =
                            nombreUsuario,

                        MensajeAuditoria =
                            $"Asignación del permiso {idPermiso} al rol '{rol.Nombre}'."
                    };

                    _context.RolesPermisos.Add(
                        rolPermiso);
                }
            }

            // =====================================================
            // AUDITORÍA DEL ROL
            // =====================================================

            rol.FechaModificacion = DateTime.Now;

            rol.IdUsuarioModificacion = idUsuario;

            rol.NombreUsuarioModificacion =
                nombreUsuario;

            rol.MensajeAuditoria =
                $"Modificación de permisos del rol '{rol.Nombre}'.";

            // =====================================================
            // GUARDAR
            // =====================================================

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // =========================================================
        // VERIFICAR EXISTENCIA
        // =========================================================
        private bool RolExists(int idrol)
        {
            return _context.Roles
                .Any(r => r.IdRol == idrol);
        }
    }
}
