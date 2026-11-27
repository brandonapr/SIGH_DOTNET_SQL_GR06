using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SIGH_GR06_ORM.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class SessionRequiredAttribute : Attribute, IAuthorizationFilter, IOrderedFilter
{
    public int Order => -1000;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (string.IsNullOrWhiteSpace(context.HttpContext.Session.GetString("UsuarioLogueado")))
        {
            context.Result = new RedirectToActionResult("Index", "Login", routeValues: null);
        }
    }
}
