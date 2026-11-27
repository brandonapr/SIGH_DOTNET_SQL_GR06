using System;
using System.Diagnostics;
using System.Web.Mvc;
using System.Web.Security;
using SIGH_DOTNET_SQL_GR06.Filters;
using SIGH_DOTNET_SQL_GR06.Models.ViewModels;
using SIGH_DOTNET_SQL_GR06.Services;

namespace SIGH_DOTNET_SQL_GR06.Controllers
{
    public class AccesoController : Controller
    {
        private readonly UsuarioService usuarioService = new UsuarioService();

        [HttpGet]
        [Route("")]
        [Route("login")]
        public ActionResult Login()
        {
            if (User.Identity.IsAuthenticated && Session["usuarioSesion"] is UsuarioSesion)
            {
                return Redirect("~/inicio");
            }
            return View("Login", new LoginViewModel());
        }

        [HttpPost]
        [Route("login")]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel modelo)
        {
            string usuario = (modelo?.UsuarioLogin ?? string.Empty).Trim();
            string clave = modelo?.Clave ?? string.Empty;

            if (string.IsNullOrWhiteSpace(usuario) || usuario.Length > 20 || string.IsNullOrWhiteSpace(clave) || clave.Length > 256)
            {
                return MostrarError(usuario, "Revise los datos de acceso e ingrese los campos requeridos.");
            }

            try
            {
                ResultadoAcceso resultado = usuarioService.Ingresar(usuario, clave);
                if (!resultado.Correcto)
                {
                    return MostrarError(usuario, resultado.Mensaje);
                }

                Session.Clear();
                Session["usuarioSesion"] = resultado.Usuario;
                Session.Timeout = 30;
                FormsAuthentication.SetAuthCookie(resultado.Usuario.Codigo, false);
                return Redirect("~/inicio");
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error de autenticación con EF6/SQL Server: {0}", ex);
                return MostrarError(usuario, "El servicio de autenticación no está disponible temporalmente. Intente nuevamente en unos minutos.");
            }
        }

        [RequiereSesion]
        [HttpGet]
        [Route("inicio")]
        public ActionResult Inicio()
        {
            return View("Inicio");
        }

        [HttpPost]
        [Route("salir")]
        [ValidateAntiForgeryToken]
        public ActionResult Salir()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return Redirect("~/login");
        }

        private ActionResult MostrarError(string usuario, string mensaje)
        {
            return View("Login", new LoginViewModel
            {
                UsuarioLogin = usuario ?? string.Empty,
                Error = mensaje
            });
        }
    }
}
