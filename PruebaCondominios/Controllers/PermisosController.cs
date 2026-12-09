using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Models;
using System.Security.Claims;

public class PermisosController : Controller
{
    private readonly ApplicationDbContext _context;

    public PermisosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // GET: Permisos
    // =========================================================
    public async Task<IActionResult> Index()
    {
        var permisos = await _context.Permisos
            .Include(p => p.PermisoPadre)
            .Where(p => p.Estado == EstadosGlobales.Activo)
            .OrderBy(p => p.IdPermisoPadre)
            .ThenBy(p => p.Orden)
            .ThenBy(p => p.Nombre)
            .ToListAsync();

        return View(permisos);
    }

    // =========================================================
    // GET: Permisos/Details/5
    // =========================================================
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permiso = await _context.Permisos
            .Include(p => p.PermisoPadre)
            .FirstOrDefaultAsync(p => p.IdPermiso == id);

        if (permiso == null)
        {
            return NotFound();
        }

        return View(permiso);
    }

    // =========================================================
    // GET: Permisos/Create
    // =========================================================
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarPermisosPadre();

        return View();
    }

    // =========================================================
    // POST: Permisos/Create
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdPermiso,Nombre,Etiqueta,Url,Orden,Visible,IdPermisoPadre,Icono,Descripcion")]
        Permiso permiso)
    {
        // Campos de auditoría
        ModelState.Remove("FechaCreacion");
        ModelState.Remove("IdUsuarioCreacion");
        ModelState.Remove("NombreUsuarioCreacion");
        ModelState.Remove("FechaModificacion");
        ModelState.Remove("IdUsuarioModificacion");
        ModelState.Remove("NombreUsuarioModificacion");
        ModelState.Remove("FechaEliminacion");
        ModelState.Remove("IdUsuarioEliminacion");
        ModelState.Remove("NombreUsuarioEliminacion");
        ModelState.Remove("MensajeAuditoria");

        // Relaciones
        ModelState.Remove("PermisoPadre");
        ModelState.Remove("PermisosHijos");
        ModelState.Remove("RolesPermisos");

        if (!ModelState.IsValid)
        {
            await CargarPermisosPadre(permiso.IdPermisoPadre);
            return View(permiso);
        }

        permiso.Estado = EstadosGlobales.Activo;
        permiso.FechaCreacion = DateTime.Now;

        var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(idUsuario, out int idUsuarioInt))
        {
            permiso.IdUsuarioCreacion = idUsuarioInt;
        }

        permiso.NombreUsuarioCreacion = User.Identity?.Name;

        permiso.MensajeAuditoria =
            $"Creación del permiso '{permiso.Nombre}'.";

        _context.Permisos.Add(permiso);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // GET: Permisos/Edit/5
    // =========================================================
    [HttpGet]
    // GET: Permisos/Edit/5
    // GET: Permisos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var permiso = await _context.Permisos
            .Include(p => p.PermisosHijos)
            .FirstOrDefaultAsync(m => m.IdPermiso == id && m.Estado == EstadosGlobales.Activo);

        if (permiso == null) return NotFound();

        // Saber si es permiso padre por tener hijos o por no tener IdPermisoPadre
        bool esPadreConHijos = permiso.PermisosHijos != null && permiso.PermisosHijos.Any();

        // Cargar la lista de posibles padres excluyendo el permiso actual
        var posiblesPadres = await _context.Permisos
            .Where(p => p.Estado == EstadosGlobales.Activo
                     && p.IdPermisoPadre == null
                     && p.IdPermiso != id)
            .OrderBy(p => p.Nombre)
            .AsNoTracking()
            .ToListAsync();

        ViewData["EsPadreConHijos"] = esPadreConHijos;
        ViewData["IdPermisoPadre"] = new SelectList(posiblesPadres, "IdPermiso", "Nombre", permiso.IdPermisoPadre);

        return View(permiso);
    }

    // =========================================================
    // POST: Permisos/Edit/5
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("IdPermiso,Nombre,Etiqueta,Url,Orden,Visible,IdPermisoPadre,Icono,Descripcion")]
        Permiso permiso)
    {
        if (id != permiso.IdPermiso)
        {
            return NotFound();
        }

        // Campos de auditoría
        ModelState.Remove("FechaCreacion");
        ModelState.Remove("IdUsuarioCreacion");
        ModelState.Remove("NombreUsuarioCreacion");
        ModelState.Remove("FechaModificacion");
        ModelState.Remove("IdUsuarioModificacion");
        ModelState.Remove("NombreUsuarioModificacion");
        ModelState.Remove("FechaEliminacion");
        ModelState.Remove("IdUsuarioEliminacion");
        ModelState.Remove("NombreUsuarioEliminacion");
        ModelState.Remove("MensajeAuditoria");

        // Relaciones
        ModelState.Remove("PermisoPadre");
        ModelState.Remove("PermisosHijos");
        ModelState.Remove("RolesPermisos");

        if (!ModelState.IsValid)
        {
            await CargarPermisosPadre(
                permiso.IdPermisoPadre,
                permiso.IdPermiso);

            return View(permiso);
        }

        var permisoExistente = await _context.Permisos
            .FirstOrDefaultAsync(p => p.IdPermiso == permiso.IdPermiso);

        if (permisoExistente == null)
        {
            return NotFound();
        }

        // Actualizar datos
        permisoExistente.Nombre = permiso.Nombre;
        permisoExistente.Etiqueta = permiso.Etiqueta;
        permisoExistente.Url = permiso.Url;
        permisoExistente.Orden = permiso.Orden;
        permisoExistente.Visible = permiso.Visible;
        permisoExistente.IdPermisoPadre = permiso.IdPermisoPadre;
        permisoExistente.Icono = permiso.Icono;
        permisoExistente.Descripcion = permiso.Descripcion;

        // Auditoría
        permisoExistente.FechaModificacion = DateTime.Now;

        var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(idUsuario, out int idUsuarioInt))
        {
            permisoExistente.IdUsuarioModificacion = idUsuarioInt;
        }

        permisoExistente.NombreUsuarioModificacion =
            User.Identity?.Name;

        permisoExistente.MensajeAuditoria =
            $"Modificación del permiso '{permisoExistente.Nombre}'.";

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // GET: Permisos/Delete/5
    // =========================================================
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var permiso = await _context.Permisos
            .Include(p => p.PermisoPadre)
            .FirstOrDefaultAsync(p => p.IdPermiso == id);

        if (permiso == null)
        {
            return NotFound();
        }

        return View(permiso);
    }

    // =========================================================
    // POST: Permisos/Delete/5
    // =========================================================
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var permiso = await _context.Permisos
            .FirstOrDefaultAsync(p => p.IdPermiso == id);

        if (permiso == null)
        {
            return NotFound();
        }

        // Eliminación lógica
        permiso.Estado = EstadosGlobales.Inactivo;
        permiso.FechaEliminacion = DateTime.Now;

        var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(idUsuario, out int idUsuarioInt))
        {
            permiso.IdUsuarioEliminacion = idUsuarioInt;
        }

        permiso.NombreUsuarioEliminacion =
            User.Identity?.Name;

        permiso.MensajeAuditoria =
            $"Desactivación del permiso '{permiso.Nombre}'.";

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // CARGAR PERMISOS PADRE
    // =========================================================
    private async Task CargarPermisosPadre(
        int? idPermisoPadreSeleccionado = null,
        int? idPermisoActual = null)
    {
        var permisosPadre = await _context.Permisos
            .Where(p =>
                p.IdPermisoPadre == null &&
                p.Estado == EstadosGlobales.Activo &&
                p.IdPermiso != idPermisoActual)
            .OrderBy(p => p.Orden)
            .ThenBy(p => p.Nombre)
            .ToListAsync();

        ViewBag.PermisosPadre = permisosPadre;
    }
}
