using System.Data.Common;
using System.Security.Cryptography;
using System.Text.Json;
using Ec.Edu.Monster.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SIGH_GR06_ORM.Filters;

namespace SIGH_GR06_ORM.Controllers;

[SessionRequired]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DepartamentosController : Controller
{
    private const string ErrorDependencias = "No se puede eliminar el departamento porque tiene personal o cargos asociados.";
    private readonly SIGHContext _context;
    private readonly IDataProtector _versionProtector;
    private readonly ILogger<DepartamentosController> _logger;

    public DepartamentosController(
        SIGHContext context,
        IDataProtectionProvider dataProtectionProvider,
        ILogger<DepartamentosController> logger)
    {
        _context = context;
        _versionProtector = dataProtectionProvider.CreateProtector("SIGH_GR06.Departamentos.Editar.v1");
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var departamentos = await _context.PedepDepars
                .AsNoTracking()
                .OrderBy(departamento => departamento.PedepCodigo)
                .ToListAsync(cancellationToken);
            return View(departamentos);
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            _logger.LogError(exception, "No se pudo consultar el catálogo de departamentos.");
            ViewBag.ErrorCarga = "No fue posible cargar los departamentos. Intente nuevamente en unos minutos.";
            return View(Array.Empty<PedepDepar>());
        }
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new PedepDepar());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(
        [Bind("PedepCodigo,PedepDescri")] PedepDepar depto,
        CancellationToken cancellationToken)
    {
        if (!NormalizarYValidar(depto))
        {
            return View(depto);
        }

        try
        {
            if (await _context.PedepDepars.AnyAsync(
                departamento => departamento.PedepCodigo == depto.PedepCodigo, cancellationToken))
            {
                ModelState.AddModelError(nameof(PedepDepar.PedepCodigo), "Ya existe un departamento con este código.");
                return View(depto);
            }

            _context.PedepDepars.Add(new PedepDepar
            {
                PedepCodigo = depto.PedepCodigo,
                PedepDescri = depto.PedepDescri
            });
            await _context.SaveChangesAsync(cancellationToken);
            TempData["Mensaje"] = $"El departamento {depto.PedepCodigo} se creó correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception) when (EsErrorSql(exception, 2601, 2627))
        {
            ModelState.AddModelError(nameof(PedepDepar.PedepCodigo), "Ya existe un departamento con este código.");
            return View(depto);
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            _logger.LogError(exception, "No se pudo crear el departamento.");
            ModelState.AddModelError(string.Empty, "No fue posible guardar el departamento. Intente nuevamente en unos minutos.");
            return View(depto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Editar(string? id, CancellationToken cancellationToken)
    {
        var codigo = NormalizarCodigo(id);
        if (string.IsNullOrEmpty(codigo) || codigo.Length > 3)
        {
            return NotFound();
        }

        try
        {
            var departamento = await _context.PedepDepars
                .AsNoTracking()
                .SingleOrDefaultAsync(depto => depto.PedepCodigo == codigo, cancellationToken);
            if (departamento is null)
            {
                return NotFound();
            }

            ViewData["Version"] = CrearVersion(departamento);
            return View(departamento);
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            _logger.LogError(exception, "No se pudo cargar el departamento para su edición.");
            TempData["Error"] = "No fue posible cargar el departamento. Intente nuevamente en unos minutos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        [Bind("PedepCodigo,PedepDescri")] PedepDepar depto,
        string? version,
        CancellationToken cancellationToken)
    {
        ViewData["Version"] = version;
        if (!NormalizarYValidar(depto))
        {
            return View(depto);
        }

        if (!LeerVersion(version, depto.PedepCodigo, out var descripcionOriginal))
        {
            ModelState.AddModelError(string.Empty, "El formulario de edición no es válido. Vuelva a abrir el departamento para continuar.");
            return View(depto);
        }

        try
        {
            var departamento = await _context.PedepDepars
                .SingleOrDefaultAsync(actual => actual.PedepCodigo == depto.PedepCodigo, cancellationToken);
            if (departamento is null)
            {
                return NotFound();
            }

            departamento.PedepDescri = depto.PedepDescri;
            var descripcion = _context.Entry(departamento).Property(actual => actual.PedepDescri);
            descripcion.OriginalValue = descripcionOriginal;
            // Fuerza la comprobación de concurrencia incluso cuando el texto enviado no cambia.
            descripcion.IsModified = true;

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                var actual = await _context.PedepDepars
                    .AsNoTracking()
                    .SingleOrDefaultAsync(registro => registro.PedepCodigo == depto.PedepCodigo, cancellationToken);
                if (actual is null)
                {
                    return NotFound();
                }

                ViewData["Version"] = CrearVersion(actual);
                ViewBag.DescripcionActual = actual.PedepDescri;
                ModelState.AddModelError(string.Empty,
                    "Otro usuario modificó este departamento. Revise la descripción actual y vuelva a guardar si desea aplicar sus cambios.");
                return View(depto);
            }

            TempData["Mensaje"] = $"El departamento {depto.PedepCodigo} se actualizó correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            _logger.LogError(exception, "No se pudo actualizar el departamento.");
            ModelState.AddModelError(string.Empty, "No fue posible actualizar el departamento. Intente nuevamente en unos minutos.");
            return View(depto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(string? id, CancellationToken cancellationToken)
    {
        var codigo = NormalizarCodigo(id);
        if (string.IsNullOrEmpty(codigo) || codigo.Length > 3)
        {
            TempData["Error"] = "Seleccione un departamento válido para eliminar.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            // No se carga la colección de personas: sus asociaciones deben conservarse intactas.
            var departamento = await _context.PedepDepars
                .SingleOrDefaultAsync(depto => depto.PedepCodigo == codigo, cancellationToken);
            if (departamento is null)
            {
                TempData["Error"] = "El departamento ya no existe.";
                return RedirectToAction(nameof(Index));
            }

            if (await _context.PeperPeople.AnyAsync(persona => persona.PedepCodigo == codigo, cancellationToken))
            {
                TempData["Error"] = ErrorDependencias;
                return RedirectToAction(nameof(Index));
            }

            _context.PedepDepars.Remove(departamento);
            await _context.SaveChangesAsync(cancellationToken);
            TempData["Mensaje"] = $"El departamento {codigo} se eliminó correctamente.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "El departamento cambió o fue eliminado por otro usuario. Actualice la lista e intente nuevamente.";
        }
        catch (DbUpdateException exception) when (EsErrorSql(exception, 547))
        {
            TempData["Error"] = ErrorDependencias;
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            _logger.LogError(exception, "No se pudo eliminar el departamento.");
            TempData["Error"] = "No fue posible eliminar el departamento. Intente nuevamente en unos minutos.";
        }

        return RedirectToAction(nameof(Index));
    }

    private bool NormalizarYValidar(PedepDepar depto)
    {
        depto.PedepCodigo = NormalizarCodigo(depto.PedepCodigo);
        depto.PedepDescri = (depto.PedepDescri ?? string.Empty).Trim().ToUpperInvariant();
        // Los Tag Helpers deben mostrar los valores normalizados, no los valores originales del POST.
        ModelState.Clear();
        TryValidateModel(depto);
        return ModelState.IsValid;
    }

    private static string NormalizarCodigo(string? codigo)
    {
        return (codigo ?? string.Empty).Trim().ToUpperInvariant();
    }

    private string CrearVersion(PedepDepar departamento)
    {
        var version = new VersionDepartamento(NormalizarCodigo(departamento.PedepCodigo), departamento.PedepDescri);
        return _versionProtector.Protect(JsonSerializer.Serialize(version));
    }

    private bool LeerVersion(string? token, string codigo, out string descripcionOriginal)
    {
        descripcionOriginal = string.Empty;
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        try
        {
            var version = JsonSerializer.Deserialize<VersionDepartamento>(_versionProtector.Unprotect(token));
            if (version is null || version.Descripcion is null
                || !string.Equals(NormalizarCodigo(version.Codigo), NormalizarCodigo(codigo), StringComparison.Ordinal))
            {
                return false;
            }

            descripcionOriginal = version.Descripcion;
            return true;
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException or ArgumentException)
        {
            return false;
        }
    }

    private static bool EsErrorSql(Exception exception, params int[] numeros)
    {
        for (Exception? actual = exception; actual is not null; actual = actual.InnerException)
        {
            if (actual is SqlException sqlException
                && sqlException.Errors.Cast<SqlError>().Any(error => numeros.Contains(error.Number)))
            {
                return true;
            }
        }

        return false;
    }

    private sealed record VersionDepartamento(string Codigo, string Descripcion);
}
