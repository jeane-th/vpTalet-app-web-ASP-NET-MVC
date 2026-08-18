using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using vpTalent.Enums;
using vpTalent.Filters;
using vpTalent.Models;
using vpTalent.Services;
using vpTalent.ViewModel;

namespace vpTalent.Controllers
{
    [Rol("GERENTE", "ANALISTA", "RECLUTADOR")]
    public class HomeController : Controller
    {
        private readonly ProcesoService _procesoService;
        private readonly EntrevistaService _entrevistaService;

        public HomeController(
            ProcesoService procesoService,
            EntrevistaService entrevistaService)
        {
            _procesoService = procesoService;
            _entrevistaService = entrevistaService;
        }


        // =========================
        // DASHBOARD
        // =========================

        [HttpGet]
        public IActionResult Index()
        {
            // =========================
            // DATOS DE SESIÓN
            // =========================

            var rol =
                HttpContext.Session.GetString("rol");

            var idUsuario =
                HttpContext.Session.GetInt32("idUsuario");

            var nombre =
                HttpContext.Session.GetString("nombre");


            // =========================
            // OBTENER PROCESOS
            // =========================

            var procesos =
                _procesoService
                    .getAllProcesos();


            // =========================
            // OBTENER ENTREVISTAS
            // =========================

            var entrevistas =
                _entrevistaService
                    .getAllEntrevistas();


            // =================================================
            // RESTRICCIÓN POR ROL
            // =================================================
            //
            // GERENTE  -> todos
            // ANALISTA -> todos
            // RECLUTADOR -> solamente sus procesos
            //
            // =================================================

            if (rol == RolUsuario.RECLUTADOR.ToString()
                && idUsuario.HasValue)
            {
                procesos =
                    procesos.Where(p =>
                        p.IdUsuario == idUsuario.Value);

                entrevistas =
                    entrevistas.Where(e =>
                        e.IdParticipacionNavigation
                            .IdProcesoNavigation
                            .IdUsuario == idUsuario.Value);
            }


            // =========================
            // FECHA ACTUAL
            // =========================

            var hoy =
                DateOnly.FromDateTime(
                    DateTime.Today);


            // =========================
            // ESTADOS
            // =========================

            var estadosProcesosActivos =
                new[]
                {
                    EstadoProcesoSeleccion.ABIERTO.ToString(),
                    EstadoProcesoSeleccion.EN_SELECCION.ToString(),
                    EstadoProcesoSeleccion.EN_ENTREVISTA.ToString(),
                    EstadoProcesoSeleccion.TERNA.ToString(),
                    EstadoProcesoSeleccion.EN_EVALUACION_CLIENTE.ToString()
                };


            // =========================
            // RESUMEN
            // =========================

            var procesosActivos =
                procesos
                    .Count(p =>
                        estadosProcesosActivos
                            .Contains(p.Estado));


            var procesosEnEvaluacionCliente =
                procesos
                    .Count(p =>
                        p.Estado ==
                        EstadoProcesoSeleccion
                            .EN_EVALUACION_CLIENTE
                            .ToString());


            var entrevistasProgramadas =
                entrevistas
                    .Count(e =>
                        e.Estado ==
                        EstadoEntrevista
                            .PROGRAMADA
                            .ToString());


            var entrevistasHoy =
                entrevistas
                    .Count(e =>
                        e.Estado ==
                        EstadoEntrevista
                            .PROGRAMADA
                            .ToString()
                        &&
                        e.FechaEntrevista == hoy);


            var entrevistasPendientesResultado =
                entrevistas
                    .Count(e =>
                        e.Estado ==
                        EstadoEntrevista
                            .REALIZADA
                            .ToString()
                        &&
                        e.Resultado ==
                        ResultadoEntrevista
                            .PENDIENTE
                            .ToString());


            // =========================
            // PROCESOS RECIENTES
            // =========================

            var procesosRecientes =
                procesos
                    .Where(p =>
                        estadosProcesosActivos
                            .Contains(p.Estado))
                    .OrderByDescending(p =>
                        p.FechaInicio)
                    .Take(5)
                    .ToList();


            // =========================
            // PRÓXIMAS ENTREVISTAS
            // =========================

            var proximasEntrevistas =
                entrevistas
                    .Where(e =>
                        e.Estado ==
                        EstadoEntrevista
                            .PROGRAMADA
                            .ToString()
                        &&
                        e.FechaEntrevista >= hoy)
                    .OrderBy(e =>
                        e.FechaEntrevista)
                    .ThenBy(e =>
                        e.HoraEntrevista)
                    .Take(5)
                    .ToList();


            // =========================
            // VIEWMODEL
            // =========================

            var model =
                new DashboardViewModel
                {
                    NombreUsuario =
                        nombre ?? "",

                    RolUsuario =
                        rol ?? "",

                    ProcesosActivos =
                        procesosActivos,

                    ProcesosEnEvaluacionCliente =
                        procesosEnEvaluacionCliente,

                    EntrevistasProgramadas =
                        entrevistasProgramadas,

                    EntrevistasHoy =
                        entrevistasHoy,

                    EntrevistasPendientesResultado =
                        entrevistasPendientesResultado,

                    ProcesosRecientes =
                        procesosRecientes,

                    ProximasEntrevistas =
                        proximasEntrevistas
                };


            return View(model);
        }


        // =========================
        // PRIVACY
        // =========================

        public IActionResult Privacy()
        {
            return View();
        }


        // =========================
        // ERROR
        // =========================

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(
                new ErrorViewModel
                {
                    RequestId =
                        Activity.Current?.Id
                        ??
                        HttpContext.TraceIdentifier
                });
        }
    }
}