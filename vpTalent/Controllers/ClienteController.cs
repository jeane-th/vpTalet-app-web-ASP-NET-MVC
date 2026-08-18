using Microsoft.AspNetCore.Mvc;
using vpTalent.Dtos;
using vpTalent.Services;
using vpTalent.ViewModel;
using vpTalent.Filters;

namespace vpTalent.Controllers
{
    [Rol("GERENTE")]
    public class ClienteController : Controller
    {
        private readonly ClienteService _clienteService;

        public ClienteController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }
        [HttpGet]
        public IActionResult Index(
                string? texto,
                string? estado,
            int page = 1)
        {
            const int tamanoPagina = 10;

            var clientes = _clienteService.getAllClientes();

            // =========================
            // BÚSQUEDA GENERAL
            // =========================
            if (!string.IsNullOrWhiteSpace(texto))
            {
                texto = texto.Trim().ToLower();

                clientes = clientes.Where(c =>
                    c.IdCliente.ToString().Contains(texto) ||
                    (c.RazonSocial ?? "").ToLower().Contains(texto) ||
                    (c.Ruc ?? "").ToLower().Contains(texto) ||
                    (c.Contacto ?? "").ToLower().Contains(texto) ||
                    (c.CargoContacto ?? "").ToLower().Contains(texto) ||
                    (c.Email ?? "").ToLower().Contains(texto) ||
                    (c.Telefono ?? "").ToLower().Contains(texto)
                );
            }

            // =========================
            // FILTRO POR ESTADO
            // =========================
            if (!string.IsNullOrWhiteSpace(estado))
            {
                clientes = clientes.Where(c =>
                    c.Estado == estado);
            }

            // =========================
            // PAGINACIÓN
            // =========================
            var totalRegistros = clientes.Count();

            var totalPaginas = (int)Math.Ceiling(
                totalRegistros / (double)tamanoPagina);

            if (page < 1)
                page = 1;

            if (totalPaginas > 0 && page > totalPaginas)
                page = totalPaginas;

            var clientesPagina = clientes
                .Skip((page - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToList();

            // =========================
            // VIEWMODEL
            // =========================
            var vm = new ReporteClienteViewModel
            {
                Clientes = clientesPagina,
                Texto = texto,
                Estado = estado,
                PaginaActual = page,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros,
                TamanoPagina = tamanoPagina
            };

            return View(vm);
        }
        // =========================
        // CREAR CLIENTE
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RegisterClienteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            // Validar RUC duplicado
            if (await _clienteService.existeRuc(dto.ruc))
            {
                ModelState.AddModelError(
                    "ruc",
                    "El RUC ya se encuentra registrado."
                );
            }

            // Validar correo duplicado
            if (await _clienteService.existeEmail(dto.email))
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

            await _clienteService.saveCliente(dto);

            return RedirectToAction("Index");
        }
        // =========================
        // DETALLE CLIENTE
        // =========================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var cliente = await _clienteService.getClienteByIdConVacantes(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // =========================
        // EDITAR CLIENTE
        // =========================

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cliente = await _clienteService.getClienteById(id);

            if (cliente == null)
            {
                return NotFound();
            }

            var dto = new RegisterClienteDto
            {
                idCliente = cliente.IdCliente,
                razonSocial = cliente.RazonSocial,
                ruc = cliente.Ruc,
                contacto = cliente.Contacto,
                cargoContacto = cliente.CargoContacto,
                email = cliente.Email,
                telefono = cliente.Telefono
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(RegisterClienteDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var cliente = await _clienteService.getClienteById(dto.idCliente);

            if (cliente == null)
            {
                return NotFound();
            }

            // Validar RUC duplicado,
            // excluyendo al cliente que estamos editando
            if (await _clienteService.existeRuc(
                dto.ruc,
                dto.idCliente))
            {
                ModelState.AddModelError(
                    "ruc",
                    "El RUC ya se encuentra registrado."
                );
            }

            // Validar correo duplicado,
            // excluyendo al cliente que estamos editando
            if (await _clienteService.existeEmail(
                dto.email,
                dto.idCliente))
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

            await _clienteService.updateCliente(dto);

            return RedirectToAction("Index");
        }

        // =========================
        // ACTIVAR CLIENTE
        // =========================

        [HttpPost]
        public async Task<IActionResult> Activar(int id)
        {
            await _clienteService.activarCliente(id);

            return RedirectToAction("Details", new { id });
        }

        // =========================
        // DESACTIVAR CLIENTE
        // =========================

        [HttpPost]
        public async Task<IActionResult> Desactivar(int id)
        {
            await _clienteService.desactivarCliente(id);

            return RedirectToAction("Details", new { id });
        }


    }
}