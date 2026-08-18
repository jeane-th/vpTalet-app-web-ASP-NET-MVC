using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace vpTalent.Filters
{
    public class RolAttribute : ActionFilterAttribute
    {
        private readonly string[] _rolesPermitidos;

        public RolAttribute(params string[] rolesPermitidos)
        {
            _rolesPermitidos = rolesPermitidos;
        }

        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            // Verificar si existe una sesión
            var rol = context.HttpContext.Session
                .GetString("rol");

            // Si no inició sesión, enviar al Login
            if (string.IsNullOrEmpty(rol))
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Login",
                    null
                );

                return;
            }

            // Verificar si el rol tiene permiso
            if (!_rolesPermitidos.Contains(
                    rol,
                    StringComparer.OrdinalIgnoreCase))
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Home",
                    null
                );

                return;
            }

            base.OnActionExecuting(context);
        }
    }
}