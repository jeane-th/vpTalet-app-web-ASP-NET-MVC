using Microsoft.AspNetCore.Mvc;
using vpTalent.Dtos;
using vpTalent.Filters;
using vpTalent.Services;
using vpTalent.ViewModel;

namespace vpTalent.Controllers
{
    [Rol("GERENTE", "ANALISTA", "RECLUTADOR")]
    public class ProcesoController : Controller
    {
        private readonly ProcesoService _procesoService;
        private readonly ClienteService _clienteService;
        private readonly VacanteService _vacanteService;
        private readonly UsuarioService _usuarioService;

        public ProcesoController(
            ProcesoService procesoService,
            ClienteService clienteService,
            VacanteService vacanteService,
            UsuarioService usuarioService)
        {
            _procesoService = procesoService;
            _clienteService = clienteService;
            _vacanteService = vacanteService;
            _usuarioService = usuarioService;
        }
        // =========================
        // LISTAR / REPORTAR PROCESOS
        // =========================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? texto,
            int? idCliente,
            int? idVacante,
            int? idUsuario,
            string? estado,
            DateOnly? fechaDesde,
            DateOnly? fechaHasta,
            int page = 1)
        {
            const int tamanoPagina = 10;

            if (page < 1)
            {
                page = 1;
            }


            // =========================
            // VALIDAR RANGO DE FECHAS
            // =========================

            if (fechaDesde.HasValue &&
                fechaHasta.HasValue &&
                fechaDesde.Value > fechaHasta.Value)
            {
                TempData["Error"] =
                    "La fecha desde no puede ser posterior a la fecha hasta.";

                fechaDesde = null;
                fechaHasta = null;
            }

            // =========================
            // RESTRICCIÓN POR ROL
            // =========================

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            if (rol == "RECLUTADOR")
            {
                idUsuario = idUsuarioSesion;
            }

            // =========================
            // OBTENER PROCESOS
            // =========================
            var resultado =
                await _procesoService.buscarProcesos(
                    texto,
                    idCliente,
                    idVacante,
                    idUsuario,
                    estado,
                    fechaDesde,
                    fechaHasta,
                    page,
                    tamanoPagina);

            // =========================
            // CREAR VIEWMODEL
            // =========================

            var model = new ProcesoIndexViewModel
            {
                Procesos = resultado.procesos,

                TotalRegistros = resultado.totalRegistros,

                PaginaActual = page,

                TamanoPagina = tamanoPagina,


                // Filtros actuales

                Texto = texto,

                IdCliente = idCliente,

                IdVacante = idVacante,

                IdUsuario = idUsuario,

                Estado = estado,

                FechaDesde = fechaDesde,

                FechaHasta = fechaHasta,


                // Datos para los combos

                Clientes = _clienteService
                    .getAllClientes()
                    .OrderBy(c => c.RazonSocial)
                    .ToList(),

                Vacantes = _vacanteService
                    .getAllVacantes()
                    .OrderBy(v => v.Cargo)
                    .ToList(),

                Usuarios = _usuarioService
                    .getAllUsuarios()
                    .OrderBy(u => u.Nombre)
                    .ThenBy(u => u.Apellido)
                    .ToList()
            };


            return View(model);
        }


        // =========================
        // DETAILS
        // =========================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var proceso = await _procesoService
                .getProcesoById(id);

            if (proceso == null)
            {
                return NotFound();
            }

            // =========================
            // RESTRICCIÓN POR ROL
            // =========================

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            if (rol == "RECLUTADOR" &&
                proceso.IdUsuario != idUsuarioSesion)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(proceso);
        }

        // =========================
        // GESTIONAR PROCESO
        // =========================

        [HttpGet]
        public async Task<IActionResult> Gestionar(int id)
        {
            var proceso =
                await _procesoService
                    .getProcesoParaGestionar(id);

            if (proceso == null)
            {
                return NotFound();
            }

            // =========================
            // RESTRICCIÓN POR ROL
            // =========================

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            if (rol == "RECLUTADOR" &&
                proceso.idUsuario != idUsuarioSesion)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(proceso);
        }






        // =========================
        // CREATE - GET
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        // =========================
        // CREATE - POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            RegisterProcesoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _procesoService.saveProceso(dto);

            return RedirectToAction(nameof(Index));
        }
        // =========================
        // CREAR PROCESO DESDE VACANTE
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearDesdeVacante(
            RegisterProcesoDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] =
                    string.Join(" ",
                        ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage));

                return RedirectToAction(
                    "Details",
                    "Vacante",
                    new { id = dto.idVacante });
            }

            try
            {
                await _procesoService.saveProceso(dto);

                TempData["Success"] =
                    "Proceso creado correctamente.";

                return RedirectToAction(
                    "Details",
                    "Vacante",
                    new { id = dto.idVacante });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(
                    "Details",
                    "Vacante",
                    new { id = dto.idVacante });
            }
        }

        // =========================
        // EDIT - GET
        // =========================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var proceso = await _procesoService
                .getProcesoById(id);

            if (proceso == null)
            {
                return NotFound();
            }

            // =========================
            // RESTRICCIÓN POR ROL
            // =========================

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            if (rol == "RECLUTADOR" &&
                proceso.IdUsuario != idUsuarioSesion)
            {
                return RedirectToAction(nameof(Index));
            }

            var dto = new RegisterProcesoDto
            {
                idProceso = proceso.IdProceso,
                idVacante = proceso.IdVacante,
                idUsuario = proceso.IdUsuario,
                fechaLimite = proceso.FechaLimite,
                cantidadCandidatosTerna =
                    proceso.CantidadCandidatosTerna
            };

            return View(dto);
        }


        // =========================
        // EDIT - POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            RegisterProcesoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _procesoService
                .updateProceso(dto);

            return RedirectToAction(
                nameof(Details),
                new { id = dto.idProceso });
        }


        // =========================
        // CERRAR PROCESO
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cerrar(
          int id,
          string motivoCierre)
        {
            var proceso = await _procesoService
                .getProcesoById(id);

            if (proceso == null)
            {
                return NotFound();
            }

            // =========================
            // RESTRICCIÓN POR ROL
            // =========================

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            if (rol == "RECLUTADOR" &&
                proceso.IdUsuario != idUsuarioSesion)
            {
                return RedirectToAction(nameof(Index));
            }

            await _procesoService
                .cerrarProceso(
                    id,
                    motivoCierre);

            return RedirectToAction(
                nameof(Details),
                new { id });
        }


        // =========================
        // CANCELAR PROCESO
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(
            int id,
            string motivoCierre)
        {
            var proceso = await _procesoService
                .getProcesoById(id);

            if (proceso == null)
            {
                return NotFound();
            }

            // =========================
            // RESTRICCIÓN POR ROL
            // =========================

            var rol = HttpContext.Session.GetString("rol");
            var idUsuarioSesion = HttpContext.Session.GetInt32("idUsuario");

            if (rol == "RECLUTADOR" &&
                proceso.IdUsuario != idUsuarioSesion)
            {
                return RedirectToAction(nameof(Index));
            }

            await _procesoService
                .cancelarProceso(
                    id,
                    motivoCierre);

            return RedirectToAction(
                nameof(Details),
                new { id });
        }


    }
}