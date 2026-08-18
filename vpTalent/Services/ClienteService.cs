using vpTalent.Dtos;
using vpTalent.Models;
using vpTalent.Repositories;
using vpTalent.ViewModel;

namespace vpTalent.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository _clienteRepository;

        public ClienteService(ClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        // =========================
        // REGISTRAR CLIENTE
        // =========================

        public async Task saveCliente(RegisterClienteDto dto)
        {
            var ultimoCliente = _clienteRepository
                .getAllClientes()
                .OrderByDescending(c => c.IdCliente)
                .FirstOrDefault();

            int siguienteNumero = 1;

            if (ultimoCliente != null)
            {
                siguienteNumero = ultimoCliente.IdCliente + 1;
            }

            dto.codigo = $"CLI-{siguienteNumero:D5}";

            await _clienteRepository.saveCliente(dto);
        }

        // =========================
        // ACTUALIZAR CLIENTE
        // =========================

        public async Task updateCliente(RegisterClienteDto dto)
        {
            await _clienteRepository.updateCliente(dto);
        }

        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<Cliente> getClienteById(int id)
        {
            return await _clienteRepository.getClienteById(id);
        }
        // =========================
        // OBTENER CLIENTES POR ID CON VACANTES
        // =========================

        public async Task<Cliente?> getClienteByIdConVacantes(int id)
        {
            return await _clienteRepository.getClienteByIdConVacantes(id);
        }
        // =========================
        // LISTAR CLIENTES
        // =========================

        public IQueryable<Cliente> getAllClientes()
        {
            return _clienteRepository.getAllClientes();
        }



        // =========================================================
        // REPORTE DE CLIENTES
        // =========================================================

        public async Task<(
            List<Cliente> clientes,
            int totalRegistros)>
            buscarClientes(
                string? texto,
                string? estado,
                int pagina,
                int tamanoPagina)
        {
            return await _clienteRepository
                .buscarClientes(
                    texto,
                    estado,
                    pagina,
                    tamanoPagina);
        }

        // =========================
        // ACTIVAR CLIENTE
        // =========================

        public async Task activarCliente(int id)
        {
            await _clienteRepository.activarCliente(id);
        }

        // =========================
        // DESACTIVAR CLIENTE
        // =========================

        public async Task desactivarCliente(int id)
        {
            await _clienteRepository.desactivarCliente(id);
        }

        // =========================
        // VALIDAR RUC - CREATE
        // =========================

        public async Task<bool> existeRuc(string ruc)
        {
            return await _clienteRepository.existeRuc(ruc);
        }

        // =========================
        // VALIDAR EMAIL - CREATE
        // =========================

        public async Task<bool> existeEmail(string email)
        {
            return await _clienteRepository.existeEmail(email);
        }

        // =========================
        // VALIDAR RUC - EDIT
        // =========================

        public async Task<bool> existeRuc(string ruc, int idCliente)
        {
            return await _clienteRepository.existeRuc(ruc, idCliente);
        }

        // =========================
        // VALIDAR EMAIL - EDIT
        // =========================

        public async Task<bool> existeEmail(string email, int idCliente)
        {
            return await _clienteRepository.existeEmail(email, idCliente);
        }
    }
}