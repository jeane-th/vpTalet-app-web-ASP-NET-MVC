using Microsoft.AspNetCore.Mvc;
using vpTalent.Dtos;
using vpTalent.Enums;
using vpTalent.Services;
using vpTalent.ViewModel;
using vpTalent.Filters;

namespace vpTalent.Controllers
{
    [Rol("GERENTE", "ANALISTA")]
    public class VacanteController : Controller
    {
        private readonly VacanteService _vacanteService;
        private readonly ClienteService _clienteService;
        private readonly UsuarioService _usuarioService;

        public VacanteController(
            VacanteService vacanteService,
            ClienteService clienteService,
            UsuarioService usuarioService)
        {
            _vacanteService = vacanteService;
            _clienteService = clienteService;
            _usuarioService = usuarioService;
        }

        // =========================
        // LISTAR / REPORTAR VACANTES
        // =========================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? texto,
            int? idCliente,
            string? estado,
            string? modalidad,
            DateOnly? fechaDesde,
            DateOnly? fechaHasta,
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
            // BUSCAR VACANTES
            // =========================

            var resultado =
                await _vacanteService.buscarVacantes(
                    texto,
                    idCliente,
                    estado,
                    modalidad,
                    fechaDesde,
                    fechaHasta,
                    page,
                    tamanoPagina);


            // =========================
            // CALCULAR TOTAL DE PÁGINAS
            // =========================

            var totalPaginas =
                (int)Math.Ceiling(
                    resultado.totalRegistros /
                    (double)tamanoPagina);


            // =========================
            // CORREGIR PÁGINA
            // =========================

            if (totalPaginas > 0 &&
                page > totalPaginas)
            {
                page = totalPaginas;

                resultado =
                    await _vacanteService.buscarVacantes(
                        texto,
                        idCliente,
                        estado,
                        modalidad,
                        fechaDesde,
                        fechaHasta,
                        page,
                        tamanoPagina);
            }


            // =========================
            // VIEWMODEL
            // =========================

            var model = new ReporteVacanteViewModel
            {
                Vacantes = resultado.vacantes,

                TotalRegistros = resultado.totalRegistros,

                PaginaActual = page,

                TamanoPagina = tamanoPagina,


                // -------------------------
                // FILTROS ACTUALES
                // -------------------------

                Texto = texto,

                IdCliente = idCliente,

                Estado = estado,

                Modalidad = modalidad,

                FechaDesde = fechaDesde,

                FechaHasta = fechaHasta,


                // -------------------------
                // CLIENTES PARA FILTRO
                // -------------------------

                Clientes = _clienteService
                    .getAllClientes()
                    .OrderBy(c => c.RazonSocial)
                    .ToList()
            };


            return View(model);
        }
        // =========================
        // CREAR VACANTE
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RegisterVacanteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _vacanteService.saveVacante(dto);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(dto);
            }
        }

        // =========================
        // BUSCAR CLIENTES ACTIVOS
        // =========================

        [HttpGet]
        public IActionResult BuscarClientes(string texto)
        {
            var clientes = _clienteService
                .getAllClientes()
                .Where(c =>
                    c.Estado == "ACTIVO" &&
                    (
                        c.RazonSocial.Contains(texto) ||
                        c.Ruc.Contains(texto)
                    ))
                .Select(c => new
                {
                    idCliente = c.IdCliente,
                    razonSocial = c.RazonSocial,
                    ruc = c.Ruc
                })
                .Take(10)
                .ToList();

            return Json(clientes);
        }
        // =========================
        // EDITAR VACANTE
        // =========================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vacante = await _vacanteService.getVacanteById(id);

            if (vacante == null)
            {
                return NotFound();
            }

            if (vacante.Estado == EstadoVacante.CANCELADA.ToString() ||
             vacante.Estado == EstadoVacante.CERRADA.ToString())
            {
                return RedirectToAction("Index");
            }

            var viewModel = new EditVacanteViewModel
            {
                idCliente = vacante.IdCliente,
                razonSocialCliente = vacante.IdClienteNavigation?.RazonSocial,
                rucCliente = vacante.IdClienteNavigation?.Ruc,

                cargo = vacante.Cargo,
                descripcion = vacante.Descripcion,
                perfil = vacante.Perfil,
                cantidadVacantes = vacante.CantidadVacantes,
                modalidad = Enum.Parse<ModalidadVacante>(
    vacante.Modalidad),
                ubicacion = vacante.Ubicacion,
                salarioMinimo = vacante.SalarioMinimo,
                salarioMaximo = vacante.SalarioMaximo,
                fechaLimite = vacante.FechaLimite
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditVacanteViewModel dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                var registerDto = new RegisterVacanteDto
                {
                    idCliente = dto.idCliente,
                    cargo = dto.cargo,
                    descripcion = dto.descripcion,
                    perfil = dto.perfil,
                    cantidadVacantes = dto.cantidadVacantes,
                    modalidad = dto.modalidad,
                    ubicacion = dto.ubicacion,
                    salarioMinimo = dto.salarioMinimo,
                    salarioMaximo = dto.salarioMaximo,
                    fechaLimite = dto.fechaLimite
                };

                await _vacanteService.updateVacante(id, registerDto);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                return View(dto);
            }
        }


        // =========================
        // VER VACANTE
        // =========================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var vacante = await _vacanteService.getVacanteById(id);

            if (vacante == null)
            {
                return NotFound();
            }

            var usuariosActivos = _usuarioService
                .getAllUsuarios()
                .Where(u => u.Estado == "ACTIVO")
                .OrderBy(u => u.Nombre)
                .ThenBy(u => u.Apellido)
                .ToList();

            ViewBag.UsuariosActivos = usuariosActivos;

            return View(vacante);
        }
        [HttpPost]
        public async Task<IActionResult> Cancelar(int id)
        {
            try
            {
                await _vacanteService.cancelarVacante(id);

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction("Index");
            }
        }
    }
}