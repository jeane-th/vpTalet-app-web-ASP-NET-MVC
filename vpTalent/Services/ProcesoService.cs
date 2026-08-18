using vpTalent.Dtos;
using vpTalent.Models;
using vpTalent.Repositories;

namespace vpTalent.Services
{
    public class ProcesoService
    {
        private readonly ProcesoRepository _procesoRepository;

        public ProcesoService(ProcesoRepository procesoRepository)
        {
            _procesoRepository = procesoRepository;
        }


        // =========================
        // REGISTRAR PROCESO
        // =========================

        public async Task saveProceso(
            RegisterProcesoDto dto)
        {
            var ultimoProceso =
                await _procesoRepository.getUltimoProceso();

            int siguienteNumero = 1;

            if (ultimoProceso != null &&
                !string.IsNullOrEmpty(ultimoProceso.Codigo))
            {
                string numero =
                    ultimoProceso.Codigo.Replace("PRO-", "");

                if (int.TryParse(
                    numero,
                    out int numeroActual))
                {
                    siguienteNumero = numeroActual + 1;
                }
            }

            string codigo =
                $"PRO-{siguienteNumero:D5}";

            await _procesoRepository
                .saveProceso(dto, codigo);
        }


        // =========================
        // ACTUALIZAR PROCESO
        // =========================

        public async Task updateProceso(
            RegisterProcesoDto dto)
        {
            await _procesoRepository
                .updateProceso(dto);
        }


        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<Proceso?> getProcesoById(int id)
        {
            return await _procesoRepository
                .getProcesoById(id);
        }


        // =========================
        // OBTENER PROCESO PARA GESTIONAR
        // =========================

        public async Task<GestionarProcesoDto?> getProcesoParaGestionar(
            int idProceso)
        {
            var proceso =
                await _procesoRepository
                    .getProcesoParaGestionar(idProceso);

            if (proceso == null)
                return null;


            // =========================================
            // CANDIDATOS
            // =========================================

            var candidatos =
                proceso.ParticipacionProcesos
                    .Select(p => new GestionarCandidatoDto
                    {
                        idParticipacion = p.IdParticipacion,

                        idPostulante = p.IdPostulante,

                        codigo = p.IdPostulanteNavigation.Codigo,

                        dni = p.IdPostulanteNavigation.Dni,

                        nombre = p.IdPostulanteNavigation.Nombre,

                        apellido = p.IdPostulanteNavigation.Apellido,

                        email = p.IdPostulanteNavigation.Email,

                        telefono = p.IdPostulanteNavigation.Telefono,

                        profesion = p.IdPostulanteNavigation.Profesion,

                        experiencia = p.IdPostulanteNavigation.Experiencia,

                        estado = p.Estado,

                        observacion = p.Observacion,

                        fechaRegistro = p.FechaRegistro
                    })
                    .ToList();


            // =========================================
            // ENTREVISTAS
            // =========================================

            var entrevistas =
                proceso.ParticipacionProcesos
                    .SelectMany(p =>
                        p.Entrevista.Select(e =>
                            new GestionarEntrevistaDto
                            {
                                idEntrevista =
                                    e.IdEntrevista,

                                idParticipacion =
                                    p.IdParticipacion,

                                idPostulante =
                                    p.IdPostulante,

                                nombrePostulante =
                                    $"{p.IdPostulanteNavigation.Nombre} " +
                                    $"{p.IdPostulanteNavigation.Apellido}",

                                fechaEntrevista =
                                    e.FechaEntrevista,

                                horaEntrevista =
                                    e.HoraEntrevista,

                                modalidad =
                                    e.Modalidad,

                                estado =
                                    e.Estado,

                                observacion =
                                    e.Observacion
                            }))
                    .OrderBy(e => e.fechaEntrevista)
                    .ThenBy(e => e.horaEntrevista)
                    .ToList();


            // =========================================
            // TERNA
            // =========================================

            var terna =
                candidatos
                    .Where(c =>
                        c.estado == "EN_TERNA")
                    .ToList();


            // =========================================
            // DTO PRINCIPAL
            // =========================================

            return new GestionarProcesoDto
            {
                // -------------------------------------
                // PROCESO
                // -------------------------------------

                idProceso =
                    proceso.IdProceso,

                codigo =
                    proceso.Codigo,

                estado =
                    proceso.Estado,

                fechaInicio =
                    proceso.FechaInicio,

                fechaLimite =
                    proceso.FechaLimite,

                fechaCierre =
                    proceso.FechaCierre,

                motivoCierre =
                    proceso.MotivoCierre,

                cantidadCandidatosTerna =
                    proceso.CantidadCandidatosTerna,


                // -------------------------------------
                // VACANTE
                // -------------------------------------

                                idVacante =
                    proceso.IdVacanteNavigation.IdVacante,

                                codigoVacante =
                    proceso.IdVacanteNavigation.Codigo,

                                cargo =
                    proceso.IdVacanteNavigation.Cargo,

                                descripcion =
                    proceso.IdVacanteNavigation.Descripcion,

                                perfil =
                    proceso.IdVacanteNavigation.Perfil,

                                cantidadVacantes =
                    proceso.IdVacanteNavigation.CantidadVacantes,

                                cantidadCubiertas =
                    proceso.IdVacanteNavigation.CantidadCubiertas,

                                modalidad =
                    proceso.IdVacanteNavigation.Modalidad.ToString(),

                                ubicacion =
                    proceso.IdVacanteNavigation.Ubicacion,

                                salarioMinimo =
                    proceso.IdVacanteNavigation.SalarioMinimo,

                                salarioMaximo =
                    proceso.IdVacanteNavigation.SalarioMaximo,

                                estadoVacante =
                    proceso.IdVacanteNavigation.Estado.ToString(),

                                fechaSolicitud =
                    proceso.IdVacanteNavigation.FechaSolicitud,

                                fechaLimiteVacante =
                    proceso.IdVacanteNavigation.FechaLimite,


                // -------------------------------------
                // CLIENTE
                // -------------------------------------

                idCliente =
                    proceso.IdVacanteNavigation.IdCliente,

                cliente =
                    proceso.IdVacanteNavigation
                        .IdClienteNavigation.RazonSocial,


                // -------------------------------------
                // RESPONSABLE
                // -------------------------------------

                idUsuario =
                    proceso.IdUsuario,

                responsable =
                    $"{proceso.IdUsuarioNavigation.Nombre} " +
                    $"{proceso.IdUsuarioNavigation.Apellido}",


                // -------------------------------------
                // LISTAS
                // -------------------------------------

                candidatos =
                    candidatos,

                entrevistas =
                    entrevistas,

                terna =
                    terna
            };
        }


        // =========================
        // LISTAR PROCESOS
        // =========================

        public IQueryable<Proceso> getAllProcesos()
        {
            return _procesoRepository
                .getAllProcesos();
        }

        // =========================
        // BUSCAR PROCESOS
        // =========================

        public async Task<(List<Proceso> procesos, int totalRegistros)>
            buscarProcesos(
                string? texto,
                int? idCliente,
                int? idVacante,
                int? idUsuario,
                string? estado,
                DateOnly? fechaDesde,
                DateOnly? fechaHasta,
                int pagina,
                int tamanoPagina)
        {
            return await _procesoRepository.buscarProcesos(
                texto,
                idCliente,
                idVacante,
                idUsuario,
                estado,
                fechaDesde,
                fechaHasta,
                pagina,
                tamanoPagina);
        }


        // =========================
        // OBTENER ÚLTIMO PROCESO
        // =========================

        public async Task<Proceso?> getUltimoProceso()
        {
            return await _procesoRepository
                .getUltimoProceso();
        }


        // =========================
        // CERRAR PROCESO
        // =========================

        public async Task cerrarProceso(
            int id,
            string motivoCierre)
        {
            await _procesoRepository
                .cerrarProceso(
                    id,
                    motivoCierre);
        }


        // =========================
        // CANCELAR PROCESO
        // =========================

        public async Task cancelarProceso(
            int id,
            string motivoCierre)
        {
            await _procesoRepository
                .cancelarProceso(
                    id,
                    motivoCierre);
        }


        // =========================
        // VALIDAR PROCESO POR VACANTE
        // =========================

        public async Task<bool> existeProcesoPorVacante(
            int idVacante)
        {
            return await _procesoRepository
                .existeProcesoPorVacante(idVacante);
        }
    }
}