using vpTalent.Dtos;
using vpTalent.Enums;
using vpTalent.Models;
using vpTalent.Repositories;

namespace vpTalent.Services
{
    public class VacanteService
    {
        private readonly VacanteRepository _vacanteRepository;
        private readonly ClienteService _clienteService;

        public VacanteService(
            VacanteRepository vacanteRepository,
            ClienteService clienteService)
        {
            _vacanteRepository = vacanteRepository;
            _clienteService = clienteService;
        }

        // =========================
        // REGISTRAR VACANTE
        // =========================

        public async Task saveVacante(RegisterVacanteDto dto)
        {
            var cliente = await _clienteService
                .getClienteById(dto.idCliente!.Value);

            if (cliente == null)
            {
                throw new Exception("El cliente seleccionado no existe.");
            }

            if (cliente.Estado != "ACTIVO")
            {
                throw new Exception("El cliente seleccionado no está activo.");
            }

            if (dto.salarioMaximo!.Value < dto.salarioMinimo!.Value)
            {
                throw new Exception(
                    "El salario máximo no puede ser menor que el salario mínimo.");
            }

            if (dto.fechaLimite!.Value < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new Exception(
                    "La fecha límite no puede ser anterior a la fecha actual.");
            }

            var ultimaVacante = await _vacanteRepository
                .getUltimaVacante();

            int siguienteNumero = 1;

            if (ultimaVacante != null)
            {
                siguienteNumero = ultimaVacante.IdVacante + 1;
            }

            string codigo = $"VAC-{siguienteNumero:D5}";

            await _vacanteRepository
                .saveVacante(dto, codigo);
        }

        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<Vacante?> getVacanteById(int id)
        {
            return await _vacanteRepository
                .getVacanteById(id);
        }

        // =========================
        // LISTAR VACANTES
        // =========================

        public IQueryable<Vacante> getAllVacantes()
        {
            return _vacanteRepository
                .getAllVacantes();
        }
        public async Task updateVacante(int id, RegisterVacanteDto dto)
        {
            var vacante = await _vacanteRepository
                .getVacanteById(id);

            if (vacante == null)
            {
                throw new Exception("La vacante no existe.");
            }

            if (dto.salarioMaximo!.Value < dto.salarioMinimo!.Value)
            {
                throw new Exception(
                    "El salario máximo no puede ser menor que el salario mínimo.");
            }

            if (dto.fechaLimite!.Value < DateOnly.FromDateTime(DateTime.Today))
            {
                throw new Exception(
                    "La fecha límite no puede ser anterior a la fecha actual.");
            }

            await _vacanteRepository
                .updateVacante(id, dto);
        }

        public async Task cancelarVacante(int id)
        {
            var vacante = await _vacanteRepository
                .getVacanteById(id);

            if (vacante == null)
            {
                throw new Exception("La vacante no existe.");
            }

            if (vacante.Estado == EstadoVacante.CANCELADA.ToString())
            {
                throw new Exception("La vacante ya está cancelada.");
            }

            if (vacante.Estado == EstadoVacante.CERRADA.ToString())
            {
                throw new Exception("No se puede cancelar una vacante cerrada.");
            }

            await _vacanteRepository
                .cancelarVacante(id);
        }

        // =========================
        // BUSCAR VACANTES
        // =========================

        public async Task<(List<Vacante> vacantes, int totalRegistros)>
            buscarVacantes(
                string? texto,
                int? idCliente,
                string? estado,
                string? modalidad,
                DateOnly? fechaDesde,
                DateOnly? fechaHasta,
                int pagina,
                int tamanoPagina)
        {
            return await _vacanteRepository
                .buscarVacantes(
                    texto,
                    idCliente,
                    estado,
                    modalidad,
                    fechaDesde,
                    fechaHasta,
                    pagina,
                    tamanoPagina);
        }
    }
}