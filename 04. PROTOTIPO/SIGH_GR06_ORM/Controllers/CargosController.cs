using System.Data.Common;
using Ec.Edu.Monster.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SIGH_GR06_ORM.Filters;

namespace SIGH_GR06_ORM.Controllers;

[SessionRequired]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CargosController(SIGHContext context, ILogger<CargosController> logger) : Controller
{
    private const string DepartamentoNoExiste = "El departamento seleccionado ya no existe.";
    private const string CargoDuplicado = "Ya existe un cargo con este código en el departamento seleccionado.";

    [HttpGet]
    public Task<IActionResult> Index(CancellationToken cancellationToken) =>
        MostrarCatalogoAsync(new PecarCargo(), editando: false, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> Crear(CancellationToken cancellationToken)
    {
        return await MostrarFormularioAsync(new PecarCargo(), cancellationToken);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(
        [FromForm, Bind(nameof(PecarCargo.PedepCodigo), nameof(PecarCargo.PecarCodigo), nameof(PecarCargo.PecarDescri))]
        PecarCargo cargo,
        CancellationToken cancellationToken,
        [FromForm] bool desdeCatalogo = false)
    {
        if (!NormalizarYValidar(cargo))
        {
            return await MostrarFormularioAsync(cargo, cancellationToken, desdeCatalogo);
        }

        try
        {
            if (!await context.PedepDepars.AnyAsync(
                departamento => departamento.PedepCodigo == cargo.PedepCodigo, cancellationToken))
            {
                ModelState.AddModelError(nameof(PecarCargo.PedepCodigo), DepartamentoNoExiste);
                return await MostrarFormularioAsync(cargo, cancellationToken, desdeCatalogo);
            }

            if (await BuscarCargo(cargo.PedepCodigo, cargo.PecarCodigo).AnyAsync(cancellationToken))
            {
                ModelState.AddModelError(nameof(PecarCargo.PecarCodigo), CargoDuplicado);
                return await MostrarFormularioAsync(cargo, cancellationToken, desdeCatalogo);
            }

            context.PecarCargos.Add(cargo);
            await context.SaveChangesAsync(cancellationToken);
            TempData["Mensaje"] = $"El cargo {cargo.PecarCodigo} se creó correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException exception) when (EsErrorSql(exception, 2601) || EsErrorSql(exception, 2627))
        {
            ModelState.AddModelError(nameof(PecarCargo.PecarCodigo), CargoDuplicado);
        }
        catch (DbUpdateException exception) when (EsErrorSql(exception, 547, "FK_PECAR_PEDEP"))
        {
            ModelState.AddModelError(nameof(PecarCargo.PedepCodigo), DepartamentoNoExiste);
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            logger.LogError(exception, "No se pudo crear el cargo.");
            ModelState.AddModelError(string.Empty, "No fue posible guardar el cargo. Intente nuevamente en unos minutos.");
        }

        return await MostrarFormularioAsync(cargo, cancellationToken, desdeCatalogo);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(string? dep, string? cargo, CancellationToken cancellationToken)
    {
        var codigoDepartamento = Normalizar(dep);
        var codigoCargo = Normalizar(cargo);
        if (!EsCodigoValido(codigoDepartamento) || !EsCodigoValido(codigoCargo))
        {
            return NotFound();
        }

        try
        {
            var registro = await BuscarCargo(codigoDepartamento, codigoCargo)
                .AsNoTracking()
                .SingleOrDefaultAsync(cancellationToken);
            if (registro is null)
            {
                return NotFound();
            }

            registro.PedepCodigo = Normalizar(registro.PedepCodigo);
            registro.PecarCodigo = Normalizar(registro.PecarCodigo);
            return await MostrarFormularioAsync(registro, cancellationToken);
        }
        catch (DbException exception)
        {
            logger.LogError(exception, "No se pudo cargar el cargo para su edición.");
            TempData["Error"] = "No fue posible cargar el cargo. Intente nuevamente en unos minutos.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        [FromForm, Bind(nameof(PecarCargo.PedepCodigo), nameof(PecarCargo.PecarCodigo), nameof(PecarCargo.PecarDescri))]
        PecarCargo cargo,
        CancellationToken cancellationToken,
        [FromForm] bool desdeCatalogo = false)
    {
        if (!NormalizarYValidar(cargo))
        {
            return await MostrarFormularioAsync(cargo, cancellationToken, desdeCatalogo, editando: true);
        }

        try
        {
            var registro = await BuscarCargo(cargo.PedepCodigo, cargo.PecarCodigo)
                .SingleOrDefaultAsync(cancellationToken);
            if (registro is null)
            {
                return NotFound();
            }

            registro.PecarDescri = cargo.PecarDescri;
            await context.SaveChangesAsync(cancellationToken);
            TempData["Mensaje"] = $"El cargo {cargo.PecarCodigo} se actualizó correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            logger.LogError(exception, "No se pudo actualizar el cargo.");
            ModelState.AddModelError(string.Empty, "No fue posible actualizar el cargo. Intente nuevamente en unos minutos.");
            return await MostrarFormularioAsync(cargo, cancellationToken, desdeCatalogo, editando: true);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(string? dep, string? cargo, CancellationToken cancellationToken)
    {
        var codigoDepartamento = Normalizar(dep);
        var codigoCargo = Normalizar(cargo);
        if (!EsCodigoValido(codigoDepartamento) || !EsCodigoValido(codigoCargo))
        {
            TempData["Error"] = "Seleccione un cargo válido para eliminar.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var registro = await BuscarCargo(codigoDepartamento, codigoCargo).SingleOrDefaultAsync(cancellationToken);
            if (registro is null)
            {
                TempData["Error"] = "El cargo ya no existe.";
                return RedirectToAction(nameof(Index));
            }

            context.PecarCargos.Remove(registro);
            await context.SaveChangesAsync(cancellationToken);
            TempData["Mensaje"] = $"El cargo {codigoCargo} se eliminó correctamente.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "El cargo ya no existe.";
        }
        catch (DbUpdateException exception) when (EsErrorSql(exception, 547, "PEPER_PERSON"))
        {
            TempData["Error"] = "No se puede eliminar el cargo porque tiene personal asociado.";
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            logger.LogError(exception, "No se pudo eliminar el cargo.");
            TempData["Error"] = "No fue posible eliminar el cargo. Intente nuevamente en unos minutos.";
        }

        return RedirectToAction(nameof(Index));
    }

    private IQueryable<PecarCargo> BuscarCargo(string dep, string cargo)
    {
        return context.PecarCargos.Where(registro => registro.PedepCodigo == dep && registro.PecarCodigo == cargo);
    }

    private async Task<IActionResult> MostrarCatalogoAsync(
        PecarCargo cargo, bool editando, CancellationToken cancellationToken)
    {
        try
        {
            var cargos = await context.PecarCargos
                .AsNoTracking()
                .Include(registro => registro.PedepCodigoNavigation)
                .OrderBy(registro => registro.PedepCodigo)
                .ThenBy(registro => registro.PecarCodigo)
                .ToListAsync(cancellationToken);
            var departamentos = await ObtenerDepartamentosAsync(cancellationToken);
            return View(nameof(Index), new CargosIndexViewModel(cargos, departamentos, cargo, editando));
        }
        catch (DbException exception)
        {
            logger.LogError(exception, "No se pudo consultar el catálogo de cargos.");
            ViewBag.ErrorCarga = "No fue posible cargar el catálogo de cargos. Intente nuevamente en unos minutos.";
            return View(nameof(Index), new CargosIndexViewModel([], [], cargo, editando));
        }
    }

    private async Task<IActionResult> MostrarFormularioAsync(
        PecarCargo cargo, CancellationToken cancellationToken, bool desdeCatalogo = false, bool editando = false)
    {
        if (desdeCatalogo)
        {
            return await MostrarCatalogoAsync(cargo, editando, cancellationToken);
        }

        try
        {
            var opciones = await ObtenerDepartamentosAsync(cancellationToken);
            ViewBag.Departamentos = new SelectList(opciones, nameof(SelectListItem.Value), nameof(SelectListItem.Text), cargo.PedepCodigo);
        }
        catch (DbException exception)
        {
            logger.LogError(exception, "No se pudo cargar la lista de departamentos para el formulario de cargos.");
            ModelState.AddModelError(string.Empty, "No fue posible cargar los departamentos. Intente nuevamente en unos minutos.");
            ViewBag.Departamentos = new SelectList(Array.Empty<SelectListItem>());
        }

        return View(cargo);
    }

    private async Task<IReadOnlyList<SelectListItem>> ObtenerDepartamentosAsync(CancellationToken cancellationToken)
    {
        var departamentos = await context.PedepDepars
            .OrderBy(departamento => departamento.PedepCodigo)
            .Select(departamento => new { departamento.PedepCodigo, departamento.PedepDescri })
            .ToListAsync(cancellationToken);
        return departamentos.Select(departamento => new SelectListItem
        {
            Value = Normalizar(departamento.PedepCodigo),
            Text = $"{departamento.PedepCodigo.Trim()} - {departamento.PedepDescri.Trim()}"
        }).ToArray();
    }

    private bool NormalizarYValidar(PecarCargo cargo)
    {
        cargo.PedepCodigo = Normalizar(cargo.PedepCodigo);
        cargo.PecarCodigo = Normalizar(cargo.PecarCodigo);
        cargo.PecarDescri = Normalizar(cargo.PecarDescri);
        // La validación se aplica a los valores normalizados de los tres campos del formulario.
        ModelState.Clear();

        if (!EsCodigoValido(cargo.PedepCodigo))
        {
            ModelState.AddModelError(nameof(PecarCargo.PedepCodigo), "Seleccione un departamento válido.");
        }

        if (!EsCodigoValido(cargo.PecarCodigo))
        {
            ModelState.AddModelError(nameof(PecarCargo.PecarCodigo), "Ingrese un código de cargo de 1 a 3 caracteres.");
        }

        if (cargo.PecarDescri.Length is < 1 or > 50)
        {
            ModelState.AddModelError(nameof(PecarCargo.PecarDescri), "Ingrese una descripción de 1 a 50 caracteres.");
        }

        return ModelState.IsValid;
    }

    private static bool EsCodigoValido(string codigo) => codigo.Length is >= 1 and <= 3;

    private static string Normalizar(string? valor) => (valor ?? string.Empty).Trim().ToUpperInvariant();

    private static bool EsErrorSql(DbUpdateException exception, int numero, string? identificador = null)
    {
        return exception.InnerException is SqlException sqlException
            && sqlException.Errors.Cast<SqlError>().Any(error => error.Number == numero
                && (identificador is null || error.Message.Contains(identificador, StringComparison.OrdinalIgnoreCase)));
    }
}
