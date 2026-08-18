using Microsoft.AspNetCore.Mvc;
using vpTalent.Dtos;
using vpTalent.Services;

namespace vpTalent.Controllers
{
    public class ParticipacionProcesoController : Controller
    {
        private readonly ParticipacionProcesoService
            _participacionProcesoService;

        private readonly ProcesoService _procesoService;

        public ParticipacionProcesoController(
            ParticipacionProcesoService participacionProcesoService,
            ProcesoService procesoService)
        {
            _participacionProcesoService =
                participacionProcesoService;

            _procesoService =
                procesoService;
        }

        // =========================
        // LISTAR PARTICIPACIONES
        // =========================

        [HttpGet]
        public IActionResult Index()
        {
            var participaciones =
                _participacionProcesoService
                    .getAllParticipacionesProceso();

            return View(participaciones);
        }

        // =========================
        // AGREGAR CANDIDATOS
        // =========================

        [HttpGet]
        public async Task<IActionResult> AgregarCandidatos(
            int idProceso,
            string? buscar = null)
        {
            var proceso =
                await _procesoService
                    .getProcesoById(idProceso);

            if (proceso == null)
            {
                return NotFound();
            }

            var postulantes =
                await _participacionProcesoService
                    .getPostulantesDisponibles(
                        idProceso,
                        buscar);

            ViewBag.IdProceso = idProceso;
            ViewBag.CodigoProceso = proceso.Codigo;
            ViewBag.Buscar = buscar;

            return View(postulantes);
        }



        // =========================
        // DETALLE DEL CANDIDATO
        // =========================

        [HttpGet]
        public async Task<IActionResult> DetalleCandidato(
            int idPostulante)
        {
            var candidato =
                await _participacionProcesoService
                    .getCandidatoDetalle(idPostulante);

            if (candidato == null)
            {
                return NotFound();
            }

            return Json(candidato);
        }


        // =========================
        // AGREGAR CANDIDATO
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarCandidato(
            int idProceso,
            int idPostulante)
        {
            if (await _participacionProcesoService
                .existeParticipacion(
                    idProceso,
                    idPostulante))
            {
                return RedirectToAction(
                    nameof(AgregarCandidatos),
                    new { idProceso });
            }

            var dto = new RegisterParticipacionProcesoDto
            {
                idProceso = idProceso,
                idPostulante = idPostulante,
                observacion = string.Empty
            };

            await _participacionProcesoService
                .saveParticipacionProceso(dto);

            return RedirectToAction(
                nameof(AgregarCandidatos),
                new { idProceso });
        }


        // =========================
        // CREAR PARTICIPACIÓN
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(
            RegisterParticipacionProcesoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Validar que el postulante no esté
            // registrado nuevamente en el mismo proceso

            if (await _participacionProcesoService
                .existeParticipacion(
                    dto.idProceso,
                    dto.idPostulante))
            {
                ModelState.AddModelError(
                    "",
                    "El postulante ya está registrado en este proceso.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _participacionProcesoService
                .saveParticipacionProceso(dto);

            return RedirectToAction("Index");
        }


        // =========================
        // DETALLE PARTICIPACIÓN
        // =========================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var participacion =
                await _participacionProcesoService
                    .getParticipacionProcesoById(id);

            if (participacion == null)
            {
                return NotFound();
            }

            return View(participacion);
        }


        // =========================
        // EDITAR PARTICIPACIÓN
        // =========================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var participacion =
                await _participacionProcesoService
                    .getParticipacionProcesoById(id);

            if (participacion == null)
            {
                return NotFound();
            }

            var dto = new RegisterParticipacionProcesoDto
            {
                idParticipacion =
                    participacion.IdParticipacion,

                idProceso =
                    participacion.IdProceso,

                idPostulante =
                    participacion.IdPostulante,

                observacion =
                    participacion.Observacion
            };

            return View(dto);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(
            RegisterParticipacionProcesoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var participacion =
                await _participacionProcesoService
                    .getParticipacionProcesoById(
                        dto.idParticipacion);

            if (participacion == null)
            {
                return NotFound();
            }

            await _participacionProcesoService
                .updateParticipacionProceso(dto);

            return RedirectToAction("Index");
        }


        // =========================
        // MARCAR NO INTERESADO
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarNoInteresado(
            int idParticipacion,
            int idProceso,
            string? observacion)
        {
            try
            {
                await _participacionProcesoService
                    .marcarNoInteresado(
                        idParticipacion,
                        observacion);

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
        }
        // =========================
        // AGREGAR A TERNA
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarATerna(
            int idParticipacion,
            int idProceso,
            string? observacion)
        {
            try
            {
                await _participacionProcesoService
                    .agregarATerna(
                        idParticipacion,
                        observacion);

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
        }

        // =========================
        // MARCAR NO SELECCIONADO
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarNoSeleccionado(
            int idParticipacion,
            int idProceso,
            string? observacion)
        {
            try
            {
                await _participacionProcesoService
                    .marcarNoSeleccionado(
                        idParticipacion,
                        observacion);

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
        }

        // =========================
        // MARCAR CONTRATADO
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarContratado(
            int idParticipacion,
            int idProceso,
            string? observacion)
        {
            try
            {
                await _participacionProcesoService
                    .marcarContratado(
                        idParticipacion,
                        observacion);

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
        }



        // =========================
        // DESCARTAR CANDIDATO
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DescartarCandidato(
            int idParticipacion,
            int idProceso)
        {
            try
            {
                await _participacionProcesoService
                    .descartarCandidato(
                        idParticipacion);

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new { id = idProceso });
            }
        }
    }
}