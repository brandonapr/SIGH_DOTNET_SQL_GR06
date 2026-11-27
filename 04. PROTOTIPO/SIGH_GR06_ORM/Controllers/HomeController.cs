using Ec.Edu.Monster.Models;
using Microsoft.AspNetCore.Mvc;

namespace SIGH_GR06_ORM.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var usuarioCodigo = HttpContext.Session.GetString("UsuarioLogueado");
        if (string.IsNullOrWhiteSpace(usuarioCodigo))
        {
            return RedirectToAction("Index", "Login");
        }

        return View(new WelcomeViewModel
        {
            UsuarioCodigo = usuarioCodigo,
            NombrePersona = HttpContext.Session.GetString("NombrePersona") ?? usuarioCodigo,
            Rol = HttpContext.Session.GetString("Rol") ?? "Sin perfil asignado"
        });
    }
}
