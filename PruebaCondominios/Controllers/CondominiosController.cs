using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaCondominios.Common.Constants;
using PruebaCondominios.Data;
using PruebaCondominios.Filters;
using PruebaCondominios.Models;
using PruebaCondominios.Common.Extensions;

public class CondominiosController : Controller
{
    private readonly ApplicationDbContext _context;

    public CondominiosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // GET: CONDOMINIOS
    // =========================================================
    [Permiso("Ver Condominios")]
    public async Task<IActionResult> Index()
    {
        var condominios = await _context.Condominios
            .Where(c => c.Estado == EstadosGlobales.Activo)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return View(condominios);
    }

    // =========================================================
    // GET: CONDOMINIOS/Details/5
    // =========================================================
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var condominio = await _context.Condominios
            .FirstOrDefaultAsync(c => c.IdCondominio == id);

        if (condominio == null)
        {
            return NotFound();
        }

        return View(condominio);
    }

    // =========================================================
    // GET: CONDOMINIOS/Create
    // =========================================================
    public IActionResult Create()
    {
        return View();
    }

    // =========================================================
    // POST: CONDOMINIOS/Create
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdCondominio,Nombre,Direccion,Ciudad,Provincia,Telefono,Email,Ruc")]
        Condominio condominio)
    {
        // Los campos de auditoría los llena el sistema,
        // no el usuario desde el formulario.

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

        ModelState.Remove("Bloques");

        if (!ModelState.IsValid)
        {
            return View(condominio);
        }

        // Estado inicial
        condominio.Estado = EstadosGlobales.Activo;

        // Auditoría
        condominio.FechaCreacion = DateTime.Now;

        var idUsuario = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (int.TryParse(idUsuario, out int id))
        {
            condominio.IdUsuarioCreacion = id;
        }

        condominio.NombreUsuarioCreacion =
            User.Identity?.Name;

        condominio.MensajeAuditoria =
            $"Creación del condominio '{condominio.Nombre}'.";

        _context.Condominios.Add(condominio);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // GET: CONDOMINIOS/Edit/5
    // =========================================================
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var condominio = await _context.Condominios
            .FirstOrDefaultAsync(c => c.IdCondominio == id);

        if (condominio == null)
        {
            return NotFound();
        }

        return View(condominio);
    }

    // =========================================================
    // POST: CONDOMINIOS/Edit/5
    // =========================================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("IdCondominio,Nombre,Direccion,Ciudad,Provincia,Telefono,Email,Ruc")]
        Condominio condominio)
    {
        if (id != condominio.IdCondominio)
        {
            return NotFound();
        }

        // Auditoría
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

        ModelState.Remove("Bloques");

        if (!ModelState.IsValid)
        {
            return View(condominio);
        }

        var condominioExistente =
            await _context.Condominios
                .FirstOrDefaultAsync(c =>
                    c.IdCondominio == condominio.IdCondominio);

        if (condominioExistente == null)
        {
            return NotFound();
        }

        // Actualizar solamente los datos editables
        condominioExistente.Nombre = condominio.Nombre;
        condominioExistente.Direccion = condominio.Direccion;
        condominioExistente.Ciudad = condominio.Ciudad;
        condominioExistente.Provincia = condominio.Provincia;
        condominioExistente.Telefono = condominio.Telefono;
        condominioExistente.Email = condominio.Email;
        condominioExistente.Ruc = condominio.Ruc;

        // Auditoría
        condominioExistente.FechaModificacion =
            DateTime.Now;

        var idUsuario = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (int.TryParse(idUsuario, out int idUsuarioInt))
        {
            condominioExistente.IdUsuarioModificacion =
                idUsuarioInt;
        }

        condominioExistente.NombreUsuarioModificacion =
            User.Identity?.Name;

        condominioExistente.MensajeAuditoria =
            $"Modificación del condominio '{condominioExistente.Nombre}'.";

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // GET: CONDOMINIOS/Delete/5
    // =========================================================
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var condominio = await _context.Condominios
            .FirstOrDefaultAsync(c => c.IdCondominio == id);

        if (condominio == null)
        {
            return NotFound();
        }

        return View(condominio);
    }

    // =========================================================
    // POST: CONDOMINIOS/Delete/5
    // =========================================================
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var condominio = await _context.Condominios
            .FirstOrDefaultAsync(c =>
                c.IdCondominio == id);

        if (condominio == null)
        {
            return NotFound();
        }

        // Eliminación lógica
        condominio.Estado =
            EstadosGlobales.Inactivo;

        // Auditoría
        condominio.FechaEliminacion =
            DateTime.Now;

        var idUsuario = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (int.TryParse(idUsuario, out int idUsuarioInt))
        {
            condominio.IdUsuarioEliminacion =
                idUsuarioInt;
        }

        condominio.NombreUsuarioEliminacion =
            User.Identity?.Name;

        condominio.MensajeAuditoria =
            $"Desactivación del condominio '{condominio.Nombre}'.";

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // =========================================================
    // EXISTE CONDOMINIO
    // =========================================================
    private bool CondominioExists(int id)
    {
        return _context.Condominios
            .Any(c => c.IdCondominio == id);
    }
}
