using Microsoft.AspNetCore.Mvc;
using vpTalent.Dtos;
using vpTalent.Enums;
using vpTalent.Filters;
using vpTalent.Services;
using vpTalent.ViewModel;

namespace vpTalent.Controllers
{
    [Rol("GERENTE")]
    public class UsuarioController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public UsuarioController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // =========================
        // LISTAR / REPORTAR USUARIOS
        // =========================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? texto,
            string? estado,
            string? rol,
            int page = 1)
        {
            const int tamanoPagina = 10;


            // =========================
            // VALIDAR PÁGINA
            // =========================

            if (page < 1)
            {
                page = 1;
            }


            // =========================
            // OBTENER USUARIOS
            // =========================

            var resultado =
                await _usuarioService.buscarUsuarios(
                    texto,
                    estado,
                    rol,
                    page,
                    tamanoPagina);


            // =========================
            // CREAR VIEWMODEL
            // =========================

            var model = new ReporteUsuarioViewModel
            {
                Usuarios = resultado.usuarios,

                TotalRegistros = resultado.totalRegistros,

                PaginaActual = page,

                TamanoPagina = tamanoPagina,


                // =========================
                // FILTROS ACTUALES
                // =========================

                Texto = texto,

                Estado = estado,

                Rol = rol
            };


            return View(model);
        }
        //==============
        // CREAR USUARIO
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(RegisterUsuarioDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.password))
            {
                ModelState.AddModelError(
                    "password",
                    "La contraseña es obligatoria."
                );
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _usuarioService.saveUsuario(dto);

                TempData["Success"] = "Usuario registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(dto);
            }
        }
        // =========================
        // DETALLE
        // =========================
        public async Task<IActionResult> Details(int id)
        {
            var usuario = await _usuarioService
                .getUsuarioById(id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // =========================
        // EDITAR
        // =========================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _usuarioService.getUsuarioById(id);

            if (usuario == null)
            {
                return NotFound();
            }

            var dto = new RegisterUsuarioDto
            {
                idUsuario = usuario.IdUsuario,
                codigo = usuario.Codigo,
                nombre = usuario.Nombre,
                apellido = usuario.Apellido,
                email = usuario.Email,
                // passwordHash = usuario.PasswordHash,
                rol = Enum.Parse<RolUsuario>(usuario.Rol)
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(RegisterUsuarioDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var usuario = await _usuarioService.getUsuarioById(dto.idUsuario);

            if (usuario == null)
            {
                return NotFound();
            }

            if (await _usuarioService.existeEmail(
                dto.email,
                dto.idUsuario))
            {
                ModelState.AddModelError(
                    "email",
                    "El correo ya se encuentra registrado."
                );


            }
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _usuarioService.updateUsuario(dto);

            return RedirectToAction("Index");
        }
        // =========================
        // ACTIVAR
        // =========================
        [HttpPost]
        public async Task<IActionResult> Activar(int id)
        {
            try
            {
                await _usuarioService.activarUsuario(id);

                TempData["Success"] = "Usuario activado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        // =========================
        // DESACTIVAR
        // =========================
        [HttpPost]
        public async Task<IActionResult> Desactivar(int id)
        {
            try
            {
                await _usuarioService.desactivarUsuario(id);

                TempData["Success"] = "Usuario desactivado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}