using Microsoft.AspNetCore.Mvc;
using vpTalent.Services;
using vpTalent.ViewModel;

namespace vpTalent.Controllers
{
    public class LoginController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public LoginController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // =========================
        // MOSTRAR LOGIN
        // =========================
        [HttpGet]
        public IActionResult Index()
        {
            var rol = HttpContext.Session.GetString("rol");

            if (!string.IsNullOrEmpty(rol))
            {
                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }

            return View();
        }
        // =========================
        // PROCESAR LOGIN
        // =========================

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _usuarioService
                .validarLogin(model.Email, model.Password);

            if (usuario == null)
            {
                ModelState.AddModelError(
                    "",
                    "Correo o contraseña incorrectos."
                );

                return View(model);
            }

            // Guardar información del usuario en Session
            HttpContext.Session.SetInt32(
                "idUsuario",
                usuario.IdUsuario
            );

            HttpContext.Session.SetString(
                "nombre",
                usuario.Nombre
            );

            HttpContext.Session.SetString(
                "rol",
                usuario.Rol.ToString()
            );

            return RedirectToAction(
                "Index",
                "Home"
            );
        }

        // =========================
        // CERRAR SESIÓN
        // =========================

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Index",
                "Login"
            );
        }
    }
}