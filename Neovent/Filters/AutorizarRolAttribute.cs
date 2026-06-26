using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Neovent.Filters
{
    public class AutorizarRolAttribute : ActionFilterAttribute
    {
        private readonly int[] _rolesPermitidos;

        public AutorizarRolAttribute(params int[] rolesPermitidos)
        {
            _rolesPermitidos = rolesPermitidos;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var idRol = context.HttpContext.Session.GetInt32("IdRol");

            if (idRol == null)
            {
                context.Result = new RedirectToActionResult("Login", "Auth", null);
                return;
            }

            if (!_rolesPermitidos.Contains(idRol.Value))
            {
                context.Result = new RedirectToActionResult("AccesoDenegado", "Auth", null);
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}