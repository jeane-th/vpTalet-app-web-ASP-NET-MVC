using Microsoft.AspNetCore.Mvc;
using vpTalent.Dtos;
using vpTalent.Enums;
using vpTalent.Filters;
using vpTalent.Services;
using vpTalent.ViewModel;

namespace vpTalent.Controllers
{
    [Rol("GERENTE", "ANALISTA", "RECLUTADOR")]
    public class EntrevistaController : Controller
    {
        private readonly EntrevistaService _entrevistaService;
        private readonly UsuarioService _usuarioService;
        private readonly ProcesoService _procesoService;

        public EntrevistaController(
            EntrevistaService entrevistaService,
            UsuarioService usuarioService,
            ProcesoService procesoService)
        {
            _entrevistaService = entrevistaService;
            _usuarioService = usuarioService;
            _procesoService = procesoService;
        }

        // =========================================================
        // INDEX
        // =========================================================
        [HttpGet]
        public IActionResult Index(
            string? buscar,
            int? idUsuario,
            string? estado,
            int? idProceso,
            DateOnly? fechaDesde,
            DateOnly? fechaHasta,
            int page = 1)
        {
            var entrevistas =
                _entrevistaService.getAllEntrevistas();
            // =========================
            // RESTRICCIÓN POR ROL
            // =========================

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            if (rol == "RECLUTADOR")
            {
                idUsuario = idUsuarioSesion;
            }

            // FILTRO RESPONSABLE
            if (idUsuario.HasValue)
            {
                entrevistas = entrevistas.Where(e =>
                    e.IdParticipacionNavigation
                        .IdProcesoNavigation
                        .IdUsuario == idUsuario.Value);
            }


            // FILTRO ESTADO
            if (!string.IsNullOrWhiteSpace(estado))
            {
                entrevistas = entrevistas.Where(e =>
                    e.Estado == estado);
            }


            // FILTRO PROCESO
            if (idProceso.HasValue)
            {
                entrevistas = entrevistas.Where(e =>
                    e.IdParticipacionNavigation
                        .IdProceso == idProceso.Value);
            }


            // FILTRO FECHA DESDE
            if (fechaDesde.HasValue)
            {
                entrevistas = entrevistas.Where(e =>
                    e.FechaEntrevista >= fechaDesde.Value);
            }


            // FILTRO FECHA HASTA
            if (fechaHasta.HasValue)
            {
                entrevistas = entrevistas.Where(e =>
                    e.FechaEntrevista <= fechaHasta.Value);
            }


            // FILTRO DE BÚSQUEDA GENERAL
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();

                entrevistas = entrevistas
                    .AsEnumerable()
                    .Where(e =>
                        // ENTREVISTA
                        e.IdEntrevista.ToString()
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || e.IdParticipacion.ToString()
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // FECHA
                        || e.FechaEntrevista
                            .ToString("dd/MM/yyyy")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // HORA
                        || e.HoraEntrevista
                            .ToString("hh:mm tt")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // MODALIDAD
                        || (e.Modalidad ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // ESTADO
                        || (e.Estado ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // RESULTADO
                        || (e.Resultado ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // OBSERVACIÓN
                        || (e.Observacion ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // COMENTARIO DEL RESULTADO
                        || (e.ComentarioResultado ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // POSTULANTE
                        || (e.IdParticipacionNavigation?
                                .IdPostulanteNavigation?
                                .Codigo ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdPostulanteNavigation?
                                .Dni ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdPostulanteNavigation?
                                .Nombre ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdPostulanteNavigation?
                                .Apellido ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdPostulanteNavigation?
                                .Email ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdPostulanteNavigation?
                                .Telefono ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdPostulanteNavigation?
                                .Profesion ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // PROCESO
                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .Codigo ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .Estado ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // VACANTE
                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .IdVacanteNavigation?
                                .Codigo ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .IdVacanteNavigation?
                                .Cargo ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .IdVacanteNavigation?
                                .Descripcion ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .IdVacanteNavigation?
                                .Perfil ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        // RESPONSABLE
                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .IdUsuarioNavigation?
                                .Nombre ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .IdUsuarioNavigation?
                                .Apellido ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)

                        || (e.IdParticipacionNavigation?
                                .IdProcesoNavigation?
                                .IdUsuarioNavigation?
                                   .Email ?? "")
                            .Contains(texto, StringComparison.OrdinalIgnoreCase)
                    )
                    .AsQueryable();
            }

            // =========================
            // PAGINACIÓN
            // =========================

            const int tamanoPagina = 10;

            if (page < 1)
            {
                page = 1;
            }

            var totalRegistros = entrevistas.Count();

            var totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)tamanoPagina);

            if (totalPaginas > 0 && page > totalPaginas)
            {
                page = totalPaginas;
            }

            var entrevistasPagina = entrevistas
                .OrderByDescending(e => e.FechaEntrevista)
                .ThenByDescending(e => e.HoraEntrevista)
                .Skip((page - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToList();
            // RESPONSABLES
            var responsables =
                _usuarioService
                    .getAllUsuarios()
                    .Where(u =>
                        u.Rol == "RECLUTADOR" &&
                        u.Estado == "ACTIVO")
                    .OrderBy(u => u.Nombre)
                    .ThenBy(u => u.Apellido)
                    .ToList();


            // PROCESOS
            var procesos =
                _procesoService
                    .getAllProcesos()
                    .OrderBy(p => p.Codigo)
                    .ToList();


            var model = new ReporteEntrevistaViewModel
            {
                // =========================
                // RESULTADOS
                // =========================

                Entrevistas = entrevistasPagina,


                // =========================
                // OPCIONES
                // =========================

                Responsables = responsables,

                Procesos = procesos,


                // =========================
                // FILTROS
                // =========================

                Buscar = buscar,

                IdUsuario = idUsuario,

                Estado = estado,

                IdProceso = idProceso,

                FechaDesde = fechaDesde,

                FechaHasta = fechaHasta,


                // =========================
                // PAGINACIÓN
                // =========================

                PaginaActual = page,

                TamanoPagina = tamanoPagina,

                TotalRegistros = totalRegistros,

                TotalPaginas = totalPaginas
            };

            return View(model);
        }

        // =========================================================
        // CREAR / PROGRAMAR ENTREVISTA
        // =========================================================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(
    RegisterEntrevistaDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(x => x.Value != null &&
                                x.Value.Errors.Any())
                    .SelectMany(x => x.Value!.Errors
                        .Select(e => new
                        {
                            Campo = x.Key,
                            Error = e.ErrorMessage
                        }))
                    .ToList();

                return BadRequest(new
                {
                    success = false,
                    message = "Los datos de la entrevista no son válidos.",
                    errores = errores
                });
            }

            try
            {
                await _entrevistaService
                    .saveEntrevista(dto);

                return Ok(new
                {
                    success = true,
                    message = "Entrevista registrada correctamente."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // =========================================================
        // DETALLE DE ENTREVISTA
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            // =========================
            // OBTENER ENTREVISTA
            // =========================

            var entrevista =
                await _entrevistaService
                    .getEntrevistaById(id);

            if (entrevista == null)
            {
                return NotFound();
            }

            // =========================
            // RESTRICCIÓN POR ROL
            // =========================

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            var idUsuarioProceso =
                entrevista
                    .IdParticipacionNavigation
                    .IdProcesoNavigation
                    .IdUsuario;

            if (rol == "RECLUTADOR" &&
                idUsuarioProceso != idUsuarioSesion)
            {
                return RedirectToAction(nameof(Index));
            }

            // =========================
            // OBTENER DETALLE
            // =========================

            var detalle =
                await _entrevistaService
                    .getDetalleEntrevistaById(id);

            if (detalle == null)
            {
                return NotFound();
            }

            return View(detalle);
        }

        // =========================================================
        // EDITAR / REPROGRAMAR
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var entrevista =
                await _entrevistaService
                    .getEntrevistaById(id);

            if (entrevista == null)
            {
                return NotFound();
            }

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            var idUsuarioProceso =
                entrevista
                    .IdParticipacionNavigation
                    .IdProcesoNavigation
                    .IdUsuario;

            if (rol == "RECLUTADOR" &&
                idUsuarioProceso != idUsuarioSesion)
            {
                return RedirectToAction(nameof(Index));
            }

            var dto = new RegisterEntrevistaDto
            {
                idEntrevista =
                    entrevista.IdEntrevista,

                idParticipacion =
                    entrevista.IdParticipacion,

                fechaEntrevista =
                    entrevista.FechaEntrevista,

                horaEntrevista =
                    entrevista.HoraEntrevista,

                modalidad =
                    Enum.Parse<ModalidadEntrevista>(
                        entrevista.Modalidad),

                estado =
                    Enum.Parse<EstadoEntrevista>(
                        entrevista.Estado),

                observacion =
                    entrevista.Observacion
            };

            return View(dto);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(
            RegisterEntrevistaDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Los datos de la entrevista no son válidos."
                });
            }

            try
            {
                await _entrevistaService
                    .updateEntrevista(dto);

                return Ok(new
                {
                    success = true,
                    message = "Entrevista reprogramada correctamente."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // =========================================================
        // CANCELAR ENTREVISTA
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> Cancelar(int id)
        {
            try
            {
                var entrevista =
                    await _entrevistaService
                        .getEntrevistaById(id);

                if (entrevista == null)
                {
                    return NotFound();
                }

                // =========================
                // RESTRICCIÓN POR ROL
                // =========================

                var rol = HttpContext.Session.GetString("rol");
                var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

                var idUsuarioProceso =
                    entrevista
                        .IdParticipacionNavigation
                        .IdProcesoNavigation
                        .IdUsuario;

                if (rol == "RECLUTADOR" &&
                    idUsuarioProceso != idUsuarioSesion)
                {
                    return RedirectToAction(nameof(Index));
                }

                await _entrevistaService
                    .cancelarEntrevista(id);

                return RedirectToAction(
                    "Details",
                    new
                    {
                        id
                    });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "Details",
                    new
                    {
                        id
                    });
            }
        }


        // =========================================================
        // REALIZAR ENTREVISTA - GET
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Realizar(
            int id,
            bool editar = false)
        {
            try
            {
                // =========================
                // OBTENER ENTREVISTA
                // =========================

                var entrevista =
                    await _entrevistaService
                        .getEntrevistaById(id);

                if (entrevista == null)
                {
                    return NotFound();
                }

                // =========================
                // RESTRICCIÓN POR ROL
                // =========================

                var rol = HttpContext.Session.GetString("rol");
                var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

                var idUsuarioProceso =
                    entrevista
                        .IdParticipacionNavigation
                        .IdProcesoNavigation
                        .IdUsuario;

                if (rol == "RECLUTADOR" &&
                    idUsuarioProceso != idUsuarioSesion)
                {
                    return RedirectToAction(nameof(Index));
                }

                // =========================
                // OBTENER DATOS
                // =========================

                var dto =
                    await _entrevistaService
                        .getDatosParaRealizar(
                            id,
                            editar);

                if (dto == null)
                {
                    return NotFound();
                }

                dto.modoEdicion = editar;

                return View(dto);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }
        // =========================================================
        // REALIZAR ENTREVISTA - POST
        // =========================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Realizar(
                     RealizarEntrevistaDto dto)
        {
            // =====================================================
            // VALIDAR DATOS
            // =====================================================

            if (!ModelState.IsValid)
            {
                var datos =
                    await _entrevistaService
                        .getDatosParaRealizar(
                            dto.idEntrevista,
                            dto.modoEdicion);

                if (datos == null)
                {
                    return NotFound();
                }

                datos.comentarioResultado =
                    dto.comentarioResultado;

                datos.modoEdicion =
                    dto.modoEdicion;

                return View(datos);
            }


            try
            {
                // =================================================
                // OBTENER ENTREVISTA
                // =================================================

                var entrevista =
                    await _entrevistaService
                        .getEntrevistaById(
                            dto.idEntrevista);

                if (entrevista == null)
                {
                    return NotFound();
                }

                // =================================================
                // RESTRICCIÓN POR ROL
                // =================================================

                var rol = HttpContext.Session.GetString("rol");
                var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

                var idUsuarioProceso =
                    entrevista
                        .IdParticipacionNavigation
                        .IdProcesoNavigation
                        .IdUsuario;

                if (rol == "RECLUTADOR" &&
                    idUsuarioProceso != idUsuarioSesion)
                {
                    return RedirectToAction(nameof(Index));
                }

                // =================================================
                // MODO EDICIÓN
                // =================================================

                if (dto.modoEdicion)
                {
                    await _entrevistaService
                        .actualizarResultadoEntrevista(
                            dto.idEntrevista,
                            dto.comentarioResultado!);

                    TempData["Success"] =
                        "Los comentarios de la entrevista fueron actualizados correctamente.";

                    return RedirectToAction(
                        "Details",
                        new
                        {
                            id = dto.idEntrevista
                        });
                }

                // =================================================
                // MODO REGISTRAR
                // =================================================

                var idUsuarioRealiza =
                    entrevista
                        .IdParticipacionNavigation
                        .IdProcesoNavigation
                        .IdUsuario;

                await _entrevistaService
                    .registrarResultadoEntrevista(
                        dto.idEntrevista,
                        idUsuarioRealiza,
                        dto.comentarioResultado!);

                TempData["Success"] =
                    "La entrevista fue registrada correctamente.";

                return RedirectToAction(
                    "Gestionar",
                    "Proceso",
                    new
                    {
                        id = entrevista
                            .IdParticipacionNavigation
                            .IdProceso
                    });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    ex.Message);


                var datos =
                    await _entrevistaService
                        .getDatosParaRealizar(
                            dto.idEntrevista,
                            dto.modoEdicion);

                if (datos == null)
                {
                    return NotFound();
                }


                datos.comentarioResultado =
                    dto.comentarioResultado;

                datos.modoEdicion =
                    dto.modoEdicion;


                return View(datos);
            }
        }
    }
}