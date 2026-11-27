using System.Web.Mvc;
using System.Web.Routing;

namespace SIGH_DOTNET_SQL_GR06
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Acceso", action = "Login", id = UrlParameter.Optional }
            );
        }
    }
}
