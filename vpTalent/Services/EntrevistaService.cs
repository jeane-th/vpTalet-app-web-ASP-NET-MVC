using vpTalent.Dtos;
using vpTalent.Enums;
using vpTalent.Models;
using vpTalent.Repositories;

namespace vpTalent.Services
{
    public class EntrevistaService
    {
        private readonly EntrevistaRepository _entrevistaRepository;

        public EntrevistaService(
            EntrevistaRepository entrevistaRepository)
        {
            _entrevistaRepository = entrevistaRepository;
        }


        // =========================================================
        // REGISTRAR / PROGRAMAR ENTREVISTA
        // =========================================================

        public async Task saveEntrevista(
            RegisterEntrevistaDto dto)
        {
            await _entrevistaRepository
                .saveEntrevista(dto);
        }


        // =========================================================
        // ACTUALIZAR / REPROGRAMAR ENTREVISTA
        // =========================================================

        public async Task updateEntrevista(
            RegisterEntrevistaDto dto)
        {
            var entrevista =
                await _entrevistaRepository
                    .getEntrevistaById(
                        dto.idEntrevista);

            if (entrevista == null)
            {
                throw new Exception(
                    "La entrevista no existe.");
            }

            if (entrevista.Estado !=
                EstadoEntrevista.PROGRAMADA.ToString())
            {
                throw new Exception(
                    "Solo se puede actualizar una entrevista programada.");
            }

            await _entrevistaRepository
                .updateEntrevista(dto);
        }


        // =========================================================
        // BUSCAR ENTREVISTA POR ID
        // =========================================================

        public async Task<Entrevistum?> getEntrevistaById(
            int id)
        {
            return await _entrevistaRepository
                .getEntrevistaById(id);
        }


        // =========================================================
        // LISTAR ENTREVISTAS
        // =========================================================

        public IQueryable<Entrevistum> getAllEntrevistas()
        {
            return _entrevistaRepository
                .getAllEntrevistas();
        }


        // =========================================================
        // OBTENER ÚLTIMA ENTREVISTA
        // =========================================================

        public async Task<Entrevistum?> getUltimaEntrevista()
        {
            return await _entrevistaRepository
                .getUltimaEntrevista();
        }


        // =========================================================
        // CANCELAR ENTREVISTA
        // =========================================================

        public async Task cancelarEntrevista(
            int idEntrevista)
        {
            var entrevista =
                await _entrevistaRepository
                    .getEntrevistaById(
                        idEntrevista);

            if (entrevista == null)
            {
                throw new Exception(
                    "La entrevista no existe.");
            }

            if (entrevista.Estado !=
                EstadoEntrevista.PROGRAMADA.ToString())
            {
                throw new Exception(
                    "Solo se puede cancelar una entrevista programada.");
            }

            await _entrevistaRepository
                .cancelarEntrevista(
                    idEntrevista);
        }


        // =========================================================
        // OBTENER DATOS PARA REALIZAR ENTREVISTA
        // =========================================================

        public async Task<RealizarEntrevistaDto?> getDatosParaRealizar(
            int idEntrevista,
            bool modoEdicion = false)
        {
            var entrevista =
                await _entrevistaRepository
                    .getEntrevistaById(
                        idEntrevista);

            if (entrevista == null)
            {
                throw new Exception(
                    "La entrevista no existe.");
            }


            if (!modoEdicion &&
                entrevista.Estado !=
                EstadoEntrevista.PROGRAMADA.ToString())
            {
                throw new Exception(
                    "Solo se puede realizar una entrevista programada.");
            }


            if (modoEdicion &&
                entrevista.Estado !=
                EstadoEntrevista.REALIZADA.ToString())
            {
                throw new Exception(
                    "Solo se puede editar una entrevista realizada.");
            }


            var dto =
                await _entrevistaRepository
                    .getDatosParaRealizar(
                        idEntrevista);

            if (dto != null)
            {
                dto.modoEdicion = modoEdicion;
            }

            return dto;
        }
        // =========================================================
        // ACTUALIZAR RESULTADO DE ENTREVISTA
        // =========================================================

        public async Task actualizarResultadoEntrevista(
            int idEntrevista,
            string comentarioResultado)
        {
            var entrevista =
                await _entrevistaRepository
                    .getEntrevistaById(
                        idEntrevista);

            if (entrevista == null)
            {
                throw new Exception(
                    "La entrevista no existe.");
            }


            if (entrevista.Estado !=
                EstadoEntrevista.REALIZADA.ToString())
            {
                throw new Exception(
                    "Solo se puede editar una entrevista realizada.");
            }


            if (string.IsNullOrWhiteSpace(
                comentarioResultado))
            {
                throw new Exception(
                    "Debe registrar los comentarios de la entrevista.");
            }


            await _entrevistaRepository
                .actualizarComentarioEntrevista(
                    idEntrevista,
                    comentarioResultado);
        }
        // =========================================================
        // REGISTRAR RESULTADO DE ENTREVISTA
        // =========================================================

        public async Task registrarResultadoEntrevista(
     int idEntrevista,
     int idUsuarioRealiza,
     string comentarioResultado)
        {
            var entrevista =
                await _entrevistaRepository
                    .getEntrevistaById(
                        idEntrevista);

            if (entrevista == null)
            {
                throw new Exception(
                    "La entrevista no existe.");
            }

            if (entrevista.Estado !=
                EstadoEntrevista.PROGRAMADA.ToString())
            {
                throw new Exception(
                    "Solo se puede registrar una entrevista programada.");
            }

            if (string.IsNullOrWhiteSpace(
                comentarioResultado))
            {
                throw new Exception(
                    "Debe registrar los comentarios de la entrevista.");
            }

            await _entrevistaRepository
                .registrarResultadoEntrevista(
                    idEntrevista,
                    idUsuarioRealiza,
                    comentarioResultado);
            //}
        }

        // =========================================================
        // OBTENER DETALLE DE ENTREVISTA
        // =========================================================

        public async Task<EntrevistaDetalleDto?> getDetalleEntrevistaById(
            int idEntrevista)
        {
            return await _entrevistaRepository
                .getDetalleEntrevistaById(
                    idEntrevista);
        }
        public async Task<(List<Entrevistum> entrevistas, int totalRegistros)>
    buscarEntrevistas(
        int? idProceso,
        int? idPostulante,
        int? idCliente,
        string? modalidad,
        string? estado,
        string? resultado,
        DateOnly? fechaDesde,
        DateOnly? fechaHasta,
        int pagina,
        int tamanoPagina)
        {
            return await _entrevistaRepository.buscarEntrevistas(
                idProceso,
                idPostulante,
                idCliente,
                modalidad,
                estado,
                resultado,
                fechaDesde,
                fechaHasta,
                pagina,
                tamanoPagina);
        }
    }
}