using vpTalent.Dtos;
using vpTalent.Models;
using vpTalent.Repositories;

namespace vpTalent.Services
{
    public class ParticipacionProcesoService
    {
        private readonly ParticipacionProcesoRepository
            _participacionProcesoRepository;

        public ParticipacionProcesoService(
            ParticipacionProcesoRepository participacionProcesoRepository)
        {
            _participacionProcesoRepository =
                participacionProcesoRepository;
        }


        // =========================
        // REGISTRAR PARTICIPACIÓN
        // =========================

        public async Task saveParticipacionProceso(
            RegisterParticipacionProcesoDto dto)
        {
            // Validar que el postulante
            // no esté ya en el proceso

            bool existe =
                await _participacionProcesoRepository
                    .existeParticipacion(
                        dto.idProceso,
                        dto.idPostulante);

            if (existe)
            {
                throw new Exception(
                    "El postulante ya está registrado en este proceso.");
            }

            await _participacionProcesoRepository
                .saveParticipacionProceso(dto);
        }


        // =========================
        // ACTUALIZAR PARTICIPACIÓN
        // =========================

        public async Task updateParticipacionProceso(
            RegisterParticipacionProcesoDto dto)
        {
            var participacion =
                await _participacionProcesoRepository
                    .getParticipacionProcesoById(
                        dto.idParticipacion);

            if (participacion == null)
            {
                throw new Exception(
                    "La participación no existe.");
            }

            await _participacionProcesoRepository
                .updateParticipacionProceso(dto);
        }


        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<ParticipacionProceso?>
            getParticipacionProcesoById(int id)
        {
            return await _participacionProcesoRepository
                .getParticipacionProcesoById(id);
        }


        // =========================
        // LISTAR PARTICIPACIONES
        // =========================

        public IQueryable<ParticipacionProceso>
            getAllParticipacionesProceso()
        {
            return _participacionProcesoRepository
                .getAllParticipacionesProceso();
        }


        // =========================
        // POSTULANTES DISPONIBLES
        // =========================

        public async Task<List<CandidatoDisponibleDto>> getPostulantesDisponibles(
            int idProceso,
            string? buscar = null)
        {
            return await _participacionProcesoRepository
                .getPostulantesDisponibles(idProceso, buscar);
        }
        // =========================
        // DETALLE DEL CANDIDATO
        // =========================

        public async Task<Postulante?> getCandidatoDetalle(
            int idPostulante)
        {
            return await _participacionProcesoRepository
                .getCandidatoDetalle(idPostulante);
        }
        // =========================
        // OBTENER ÚLTIMA PARTICIPACIÓN
        // =========================

        public async Task<ParticipacionProceso?>
            getUltimaParticipacionProceso()
        {
            return await _participacionProcesoRepository
                .getUltimaParticipacionProceso();
        }


        // =========================
        // VALIDAR PARTICIPACIÓN
        // =========================

        public async Task<bool> existeParticipacion(
            int idProceso,
            int idPostulante)
        {
            return await _participacionProcesoRepository
                .existeParticipacion(
                    idProceso,
                    idPostulante);
        }


        // =========================
        // MARCAR NO INTERESADO
        // =========================

        public async Task marcarNoInteresado(
            int idParticipacion,
            string? observacion)
        {
            var participacion =
                await _participacionProcesoRepository
                    .getParticipacionProcesoById(
                        idParticipacion);

            if (participacion == null)
            {
                throw new Exception(
                    "La participación no existe.");
            }

            await _participacionProcesoRepository
                .marcarNoInteresado(
                    idParticipacion,
                    observacion);
        }

        // =========================
        // AGREGAR A TERNA
        // =========================

        public async Task agregarATerna(
            int idParticipacion,
            string? observacion)
        {
            var participacion =
                await _participacionProcesoRepository
                    .getParticipacionProcesoById(
                        idParticipacion);

            if (participacion == null)
            {
                throw new Exception(
                    "La participación no existe.");
            }

            await _participacionProcesoRepository
                .agregarATerna(
                    idParticipacion,
                    observacion);
        }

        // =========================
        // MARCAR NO SELECCIONADO
        // =========================

        public async Task marcarNoSeleccionado(
            int idParticipacion,
            string? observacion)
        {
            var participacion =
                await _participacionProcesoRepository
                    .getParticipacionProcesoById(
                        idParticipacion);

            if (participacion == null)
            {
                throw new Exception(
                    "La participación no existe.");
            }

            await _participacionProcesoRepository
                .marcarNoSeleccionado(
                    idParticipacion,
                    observacion);
        }

        // =========================
        // MARCAR CONTRATADO
        // =========================

        public async Task marcarContratado(
            int idParticipacion,
            string? observacion)
        {
            var participacion =
                await _participacionProcesoRepository
                    .getParticipacionProcesoById(
                        idParticipacion);

            if (participacion == null)
            {
                throw new Exception(
                    "La participación no existe.");
            }

            await _participacionProcesoRepository
                .marcarContratado(
                    idParticipacion,
                    observacion);
        }

        // =========================
        // DESCARTAR CANDIDATO
        // =========================

        public async Task descartarCandidato(
            int idParticipacion)
        {
            var participacion =
                await _participacionProcesoRepository
                    .getParticipacionProcesoById(
                        idParticipacion);

            if (participacion == null)
            {
                throw new Exception(
                    "La participación no existe.");
            }

            await _participacionProcesoRepository
                .descartarCandidato(
                    idParticipacion);
        }

        // =========================
        // Listar participaciones por idPostulante
        // =========================
        public async Task<List<ParticipacionProceso>>
    getParticipacionesByPostulante(int idPostulante)
        {
            return await _participacionProcesoRepository
                .getParticipacionesByPostulante(idPostulante);
        }

    }
}