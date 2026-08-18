using Microsoft.AspNetCore.Mvc;
using vpTalent.Dtos;
using vpTalent.Filters;
using vpTalent.Services;
using vpTalent.ViewModel;

namespace vpTalent.Controllers
{
    [Rol("GERENTE", "ANALISTA", "RECLUTADOR")]
    public class PostulanteController : Controller
    {
        private readonly PostulanteService _postulanteService;

        private readonly ParticipacionProcesoService _participacionProcesoService;

        public PostulanteController(
                PostulanteService postulanteService,
                ParticipacionProcesoService participacionProcesoService)
        {
            _postulanteService = postulanteService;
            _participacionProcesoService = participacionProcesoService;
        }

        // =========================
        // LISTAR POSTULANTES
        // =========================
        [HttpGet]
        public async Task<IActionResult> Index(
            string? texto,
            string? estado,
            string? situacion = null,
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
            // BUSCAR POSTULANTES
            // =========================

            var resultado =
                await _postulanteService
                    .buscarPostulantes(
                        texto,
                        estado,
                        situacion,
                        page,
                        tamanoPagina);


            // =========================
            // CREAR VIEWMODEL
            // =========================

            var model = new ReportePostulanteViewModel
            {
                Postulantes = resultado.postulantes,

                TotalRegistros = resultado.totalRegistros,

                PaginaActual = page,

                TamanoPagina = tamanoPagina,

                Texto = texto,

                Estado = estado,

                Situacion = situacion
            };


            return View(model);
        }

        // =========================
        // CREAR POSTULANTE
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RegisterPostulanteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Validar DNI duplicado
            if (await _postulanteService.existeDni(dto.dni!))
            {
                ModelState.AddModelError(
                    "dni",
                    "El DNI ya se encuentra registrado.");
            }

            // Validar correo duplicado
            if (await _postulanteService.existeEmail(dto.email!))
            {
                ModelState.AddModelError(
                    "email",
                    "El correo ya se encuentra registrado.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _postulanteService
                    .savePostulante(dto);

                TempData["Success"] =
                    "Postulante registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(dto);
            }
        }

        // =========================
        // DETALLE POSTULANTE
        // =========================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var postulante = await _postulanteService
                .getPostulanteById(id);

            if (postulante == null)
            {
                return NotFound();
            }

            var participaciones =
                await _participacionProcesoService
                    .getParticipacionesByPostulante(id);

            var model = new PostulanteDetailsViewModel
            {
                Postulante = postulante,
                Participaciones = participaciones
            };

            return View(model);
        }

        // =========================
        // EDITAR POSTULANTE
        // =========================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var postulante = await _postulanteService
                .getPostulanteById(id);

            if (postulante == null)
            {
                return NotFound();
            }

            var dto = new RegisterPostulanteDto
            {
                idPostulante = postulante.IdPostulante,
                dni = postulante.Dni,
                nombre = postulante.Nombre,
                apellido = postulante.Apellido,
                email = postulante.Email,
                telefono = postulante.Telefono,
                profesion = postulante.Profesion,
                experiencia = postulante.Experiencia,
                rutaCv = postulante.RutaCv
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(
            RegisterPostulanteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var postulante = await _postulanteService
                .getPostulanteById(dto.idPostulante);

            if (postulante == null)
            {
                return NotFound();
            }

            // Validar DNI duplicado,
            // excluyendo al postulante actual
            if (await _postulanteService.existeDni(
                dto.dni!,
                dto.idPostulante))
            {
                ModelState.AddModelError(
                    "dni",
                    "El DNI ya se encuentra registrado.");
            }

            // Validar correo duplicado,
            // excluyendo al postulante actual
            if (await _postulanteService.existeEmail(
                dto.email!,
                dto.idPostulante))
            {
                ModelState.AddModelError(
                    "email",
                    "El correo ya se encuentra registrado.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _postulanteService
                    .updatePostulante(dto);

                TempData["Success"] =
                    "Postulante actualizado correctamente.";

                return RedirectToAction(
                    "Details",
                    new { id = dto.idPostulante });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(dto);
            }
        }

        // =========================
        // ACTIVAR POSTULANTE
        // =========================

        [HttpPost]
        public async Task<IActionResult> Activar(int id)
        {
            try
            {
                await _postulanteService
                    .activarPostulante(id);

                TempData["Success"] =
                    "Postulante activado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                "Details",
                new { id });
        }

        // =========================
        // DESACTIVAR POSTULANTE
        // =========================

        [HttpPost]
        public async Task<IActionResult> Desactivar(int id)
        {
            try
            {
                await _postulanteService
                    .desactivarPostulante(id);

                TempData["Success"] =
                    "Postulante desactivado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(
                "Details",
                new { id });
        }
    }
}