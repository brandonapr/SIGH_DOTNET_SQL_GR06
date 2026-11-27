using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using SIGH_DOTNET_SQL_GR06.Models.ViewModels;

namespace SIGH_DOTNET_SQL_GR06.Filters
{
    public sealed class RequiereSesionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var http = filterContext.HttpContext;
            var sesion = http.Session;
            var usuario = sesion?["usuarioSesion"] as UsuarioSesion;

            if (!http.User.Identity.IsAuthenticated || usuario == null)
            {
                FormsAuthentication.SignOut();
                if (sesion != null) sesion.Abandon();
                filterContext.Result = new RedirectResult("~/login");
                return;
            }

            http.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            http.Response.Cache.SetNoStore();
            http.Response.AppendHeader("Pragma", "no-cache");
        }
    }
}
