using System.Data.Common;
using Ec.Edu.Monster.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SIGH_GR06_ORM.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class LoginController : Controller
{
    private readonly SIGHContext _context;
    private readonly ILogger<LoginController> _logger;

    public LoginController(SIGHContext context, ILogger<LoginController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (!string.IsNullOrWhiteSpace(HttpContext.Session.GetString("UsuarioLogueado")))
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ingresar(
        string? usuarioLogin,
        string? clave,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(HttpContext.Session.GetString("UsuarioLogueado")))
        {
            return RedirectToAction("Index", "Home");
        }

        var model = new LoginViewModel
        {
            UsuarioLogin = usuarioLogin?.Trim() ?? string.Empty,
            Clave = clave ?? string.Empty
        };

        if (!TryValidateModel(model))
        {
            return LoginError(model, "Revise los datos de acceso e ingrese los campos requeridos.");
        }

        try
        {
            var usuario = await _context.XeusuUsuars
                .AsNoTracking()
                .Include(u => u.PeperCodigoNavigation)
                .Include(u => u.XeestCodigoNavigation)
                .Include(u => u.XeuxpUsupes)
                    .ThenInclude(asignacion => asignacion.XeperCodigoNavigation)
                .SingleOrDefaultAsync(u => u.XeusuCodigo == model.UsuarioLogin, cancellationToken);

            if (usuario is null)
            {
                return LoginError(model, "El usuario ingresado no existe. Verifique sus datos.");
            }

            var estado = usuario.XeestCodigo.Trim();
            if (estado == "B")
            {
                return LoginError(model, "La cuenta está bloqueada por exceso de intentos fallidos. Comuníquese con el administrador.");
            }

            if (estado == "I")
            {
                return LoginError(model, "La cuenta está inactiva. Comuníquese con el administrador.");
            }

            if (estado != "A")
            {
                return LoginError(model, "La cuenta no está habilitada para iniciar sesión. Comuníquese con el administrador.");
            }

            // El taller utiliza contraseñas heredadas en texto plano; no se altera la clave ingresada.
            if (!string.Equals(usuario.XeusuPasswo, model.Clave, StringComparison.Ordinal))
            {
                // Cada SET usa el contador original en una única actualización SQL atómica.
                await _context.XeusuUsuars
                    .Where(u => u.XeusuCodigo == usuario.XeusuCodigo && u.XeestCodigo == "A")
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(u => u.XeusuIntfal,
                            u => u.XeusuIntfal >= 2m ? 3m : u.XeusuIntfal + 1m)
                        .SetProperty(u => u.XeestCodigo,
                            u => u.XeusuIntfal >= 2m ? "B" : "A")
                        .SetProperty(u => u.XeusuFecmod, DateTime.Now), cancellationToken);

                var resultado = await _context.XeusuUsuars
                    .AsNoTracking()
                    .Where(u => u.XeusuCodigo == usuario.XeusuCodigo)
                    .Select(u => new { u.XeusuIntfal, u.XeestCodigo })
                    .SingleOrDefaultAsync(cancellationToken);

                if (resultado?.XeestCodigo.Trim() == "B")
                {
                    return LoginError(model, "La cuenta ha sido bloqueada tras tres intentos fallidos consecutivos. Comuníquese con el administrador.");
                }

                if (resultado is null || resultado.XeestCodigo.Trim() != "A")
                {
                    return LoginError(model, "La cuenta ya no está habilitada para iniciar sesión. Comuníquese con el administrador.");
                }

                var restantes = Math.Max(0, 3 - (int)resultado.XeusuIntfal);
                var mensaje = restantes == 1
                    ? "Contraseña incorrecta. Le queda 1 intento antes del bloqueo."
                    : $"Contraseña incorrecta. Le quedan {restantes} intentos antes del bloqueo.";
                return LoginError(model, mensaje);
            }

            var actualizados = await _context.XeusuUsuars
                .Where(u => u.XeusuCodigo == usuario.XeusuCodigo && u.XeestCodigo == "A")
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(u => u.XeusuIntfal, 0m)
                    .SetProperty(u => u.XeusuFecmod, DateTime.Now), cancellationToken);

            if (actualizados == 0)
            {
                return LoginError(model, "El estado de la cuenta cambió durante la validación. Intente nuevamente o comuníquese con el administrador.");
            }

            var hoy = DateOnly.FromDateTime(DateTime.Today);
            var perfiles = usuario.XeuxpUsupes
                .Where(asignacion => asignacion.XeuxpFecasi <= hoy
                    && (asignacion.XeuxpFecret is null || asignacion.XeuxpFecret >= hoy))
                .Select(asignacion =>
                {
                    var descripcion = asignacion.XeperCodigoNavigation?.XeperDescri;
                    return string.IsNullOrWhiteSpace(descripcion)
                        ? asignacion.XeperCodigo.Trim()
                        : descripcion.Trim();
                })
                .Where(perfil => !string.IsNullOrWhiteSpace(perfil))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(perfil => perfil, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            var rol = perfiles.Length == 0 ? "Sin perfil asignado" : string.Join(", ", perfiles);
            var persona = usuario.PeperCodigoNavigation;
            var nombre = $"{persona.PeperNombre.Trim()} {persona.PeperApelli.Trim()}".Trim();

            HttpContext.Session.Clear();
            HttpContext.Session.SetString("UsuarioLogueado", usuario.XeusuCodigo);
            HttpContext.Session.SetString("NombrePersona", string.IsNullOrWhiteSpace(nombre) ? usuario.XeusuCodigo : nombre);
            HttpContext.Session.SetString("Rol", rol);

            return RedirectToAction("Index", "Home");
        }
        catch (Exception exception) when (exception is DbException or DbUpdateException)
        {
            _logger.LogError(exception, "No se pudo completar la autenticación por un error de acceso a datos.");
            return LoginError(model, "El servicio de autenticación no está disponible temporalmente. Intente nuevamente en unos minutos.");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Salir()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Login");
    }

    private ViewResult LoginError(LoginViewModel model, string mensaje)
    {
        model.Clave = string.Empty;
        ModelState.Remove(nameof(LoginViewModel.Clave));
        ViewBag.Error = mensaje;
        return View("Index", model);
    }
}

