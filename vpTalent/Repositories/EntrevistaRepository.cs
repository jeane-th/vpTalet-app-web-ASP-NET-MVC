using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using vpTalent.Data;
using vpTalent.Dtos;
using vpTalent.Models;

namespace vpTalent.Repositories
{
    public class EntrevistaRepository
    {
        private readonly AppDbContext _appDbContext;

        public EntrevistaRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        // =========================================================
        // REGISTRAR / PROGRAMAR ENTREVISTA
        // =========================================================

        public async Task saveEntrevista(
            RegisterEntrevistaDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter(
                    "@idParticipacion",
                    dto.idParticipacion),

                new SqlParameter(
                    "@fechaEntrevista",
                    dto.fechaEntrevista),

                new SqlParameter(
                    "@horaEntrevista",
                    dto.horaEntrevista),

                new SqlParameter(
                    "@modalidad",
                    dto.modalidad.ToString()),

                new SqlParameter(
                    "@observacion",
                    (object?)dto.observacion ?? DBNull.Value)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC RegistrarEntrevista " +
                    "@idParticipacion," +
                    "@fechaEntrevista," +
                    "@horaEntrevista," +
                    "@modalidad," +
                    "@observacion",
                    parametros);
        }


        // =========================================================
        // ACTUALIZAR / REPROGRAMAR ENTREVISTA
        // =========================================================

        public async Task updateEntrevista(
            RegisterEntrevistaDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter(
                    "@idEntrevista",
                    dto.idEntrevista),

                new SqlParameter(
                    "@fechaEntrevista",
                    dto.fechaEntrevista),

                new SqlParameter(
                    "@horaEntrevista",
                    dto.horaEntrevista),

                new SqlParameter(
                    "@modalidad",
                    dto.modalidad.ToString()),

                new SqlParameter(
                    "@observacion",
                    (object?)dto.observacion ?? DBNull.Value)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActualizarEntrevista " +
                    "@idEntrevista," +
                    "@fechaEntrevista," +
                    "@horaEntrevista," +
                    "@modalidad," +
                    "@observacion",
                    parametros);
        }


        // =========================================================
        // BUSCAR ENTREVISTA POR ID
        // =========================================================

        public async Task<Entrevistum?> getEntrevistaById(
            int id)
        {
            return await _appDbContext.Entrevista
                .Include(e => e.IdParticipacionNavigation)
                    .ThenInclude(pp => pp.IdProcesoNavigation)
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    e => e.IdEntrevista == id);
        }


        // =========================================================
        // LISTAR ENTREVISTAS
        // =========================================================

        public IQueryable<Entrevistum> getAllEntrevistas()
        {
            return _appDbContext.Entrevista
                .Include(e => e.IdParticipacionNavigation)
                    .ThenInclude(pp => pp.IdPostulanteNavigation)

                .Include(e => e.IdParticipacionNavigation)
                    .ThenInclude(pp => pp.IdProcesoNavigation)
                        .ThenInclude(p => p.IdVacanteNavigation)

                .Include(e => e.IdParticipacionNavigation)
                    .ThenInclude(pp => pp.IdProcesoNavigation)
                        .ThenInclude(p => p.IdUsuarioNavigation)

                .AsNoTracking();
        }

        // =========================================================
        // OBTENER ÚLTIMA ENTREVISTA
        // =========================================================

        public async Task<Entrevistum?> getUltimaEntrevista()
        {
            return await _appDbContext.Entrevista
                .AsNoTracking()
                .OrderByDescending(
                    e => e.IdEntrevista)
                .FirstOrDefaultAsync();
        }


        // =========================================================
        // CANCELAR ENTREVISTA
        // =========================================================

        public async Task cancelarEntrevista(
            int idEntrevista)
        {
            var parametro =
                new SqlParameter(
                    "@idEntrevista",
                    idEntrevista);

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC CancelarEntrevista " +
                    "@idEntrevista",
                    parametro);
        }


        // =========================================================
        // REGISTRAR RESULTADO DE ENTREVISTA
        // =========================================================

        public async Task registrarResultadoEntrevista(
    int idEntrevista,
    int idUsuarioRealiza,
    string comentarioResultado)
        {
            var parametros = new[]
            {
        new SqlParameter(
            "@idEntrevista",
            idEntrevista),

        new SqlParameter(
            "@idUsuarioRealiza",
            idUsuarioRealiza),

        new SqlParameter(
            "@comentarioResultado",
            comentarioResultado)
    };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC RegistrarResultadoEntrevista " +
                    "@idEntrevista," +
                    "@idUsuarioRealiza," +
                    "@comentarioResultado",
                    parametros);
        }

        // =========================================================
        // ACTUALIZAR COMENTARIOS DE ENTREVISTA REALIZADA
        // =========================================================

        public async Task actualizarComentarioEntrevista(
            int idEntrevista,
            string comentarioResultado)
        {
            var parametros = new[]
            {
        new SqlParameter(
            "@idEntrevista",
            idEntrevista),

        new SqlParameter(
            "@comentarioResultado",
            comentarioResultado)
    };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActualizarComentarioEntrevista " +
                    "@idEntrevista," +
                    "@comentarioResultado",
                    parametros);
        }

        // =========================================================
        // OBTENER DATOS PARA REALIZAR ENTREVISTA
        // =========================================================

        public async Task<RealizarEntrevistaDto?> getDatosParaRealizar(
            int idEntrevista)
        {
            var resultado =
                await _appDbContext.Entrevista

                    .AsNoTracking()

                    .Where(e =>
                        e.IdEntrevista == idEntrevista)

                    .Select(e =>
                        new RealizarEntrevistaDto
                        {
                            // =====================================
                            // ENTREVISTA
                            // =====================================

                            idEntrevista =
                                e.IdEntrevista,

                            idParticipacion =
                                e.IdParticipacion,


                            // =====================================
                            // POSTULANTE
                            // =====================================

                            idPostulante =
                                e.IdParticipacionNavigation
                                    .IdPostulante,

                            codigoPostulante =
                                e.IdParticipacionNavigation
                                    .IdPostulanteNavigation
                                    .Codigo,

                            nombrePostulante =
                                e.IdParticipacionNavigation
                                    .IdPostulanteNavigation
                                    .Nombre
                                + " " +
                                e.IdParticipacionNavigation
                                    .IdPostulanteNavigation
                                    .Apellido,

                            dni =
                                e.IdParticipacionNavigation
                                    .IdPostulanteNavigation
                                    .Dni,

                            email =
                                e.IdParticipacionNavigation
                                    .IdPostulanteNavigation
                                    .Email,

                            telefono =
                                e.IdParticipacionNavigation
                                    .IdPostulanteNavigation
                                    .Telefono,

                            profesion =
                                e.IdParticipacionNavigation
                                    .IdPostulanteNavigation
                                    .Profesion,

                            experiencia =
                                e.IdParticipacionNavigation
                                    .IdPostulanteNavigation
                                    .Experiencia,

                            // =====================================
                            // VACANTE
                            // =====================================

                            codigoVacante =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .Codigo,

                            cargo =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .Cargo,

                            descripcionVacante =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .Descripcion,

                            perfil =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .Perfil,

                            cantidadVacantes =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .CantidadVacantes,

                            cantidadCubiertas =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .CantidadCubiertas,

                            modalidadVacante =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .Modalidad,

                            ubicacion =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .Ubicacion,

                            salarioMinimo =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .SalarioMinimo,

                            salarioMaximo =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .SalarioMaximo,

                            fechaSolicitud =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .FechaSolicitud,

                            fechaLimiteVacante =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .FechaLimite,

                            estadoVacante =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .Estado,


                            // =====================================
                            // CLIENTE
                            // =====================================

                            cliente =
                                e.IdParticipacionNavigation
                                    .IdProcesoNavigation
                                    .IdVacanteNavigation
                                    .IdClienteNavigation
                                    .RazonSocial,

                            // =====================================
                            // PROGRAMACIÓN
                            // =====================================

                            fechaEntrevista =
                                e.FechaEntrevista,

                            horaEntrevista =
                                e.HoraEntrevista,

                            modalidad =
                                Enum.Parse<
                                    vpTalent.Enums.ModalidadEntrevista>(
                                        e.Modalidad),

                            observacion =
                                e.Observacion,


                            // =====================================
                            // RESULTADO
                            // =====================================

                            comentarioResultado =
                                e.ComentarioResultado
                        })

                    .FirstOrDefaultAsync();

            return resultado;
        }

        // =========================================================
        // OBTENER DETALLE DE ENTREVISTA
        // =========================================================

        public async Task<EntrevistaDetalleDto?> getDetalleEntrevistaById(
            int idEntrevista)
        {
            return await _appDbContext.Entrevista
                .AsNoTracking()
                .Where(e =>
                    e.IdEntrevista == idEntrevista)
                .Select(e => new EntrevistaDetalleDto
                {
                    IdEntrevista =
                        e.IdEntrevista,

                    NombrePostulante =
                        e.IdParticipacionNavigation
                            .IdPostulanteNavigation
                            .Nombre
                        + " " +
                        e.IdParticipacionNavigation
                            .IdPostulanteNavigation
                            .Apellido,

                    FechaEntrevista =
                        e.FechaEntrevista,

                    HoraEntrevista =
                        e.HoraEntrevista,

                    Modalidad =
                        e.Modalidad,

                    Observacion =
                        e.Observacion,

                    Estado =
                        e.Estado,

                    Resultado =
                        e.Resultado,

                    UsuarioRealiza =
                        e.IdUsuarioRealizaNavigation != null
                            ? e.IdUsuarioRealizaNavigation.Nombre
                              + " " +
                              e.IdUsuarioRealizaNavigation.Apellido
                            : null,

                    ComentarioResultado =
                        e.ComentarioResultado
                })
                .FirstOrDefaultAsync();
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
            var query = _appDbContext.Entrevista
                .Include(e => e.IdParticipacionNavigation)
                    .ThenInclude(p => p.IdProcesoNavigation)
                        .ThenInclude(p => p.IdVacanteNavigation)
                            .ThenInclude(v => v.IdClienteNavigation)

                .Include(e => e.IdParticipacionNavigation)
                    .ThenInclude(p => p.IdProcesoNavigation)
                        .ThenInclude(p => p.IdUsuarioNavigation)

                .Include(e => e.IdParticipacionNavigation)
                    .ThenInclude(p => p.IdPostulanteNavigation)

                .AsNoTracking()
                .AsQueryable();


            // =========================
            // PROCESO
            // =========================

            if (idProceso.HasValue)
            {
                query = query.Where(e =>
                    e.IdParticipacionNavigation.IdProceso
                        == idProceso.Value);
            }


            // =========================
            // POSTULANTE
            // =========================

            if (idPostulante.HasValue)
            {
                query = query.Where(e =>
                    e.IdParticipacionNavigation.IdPostulante
                        == idPostulante.Value);
            }


            // =========================
            // CLIENTE
            // =========================

            if (idCliente.HasValue)
            {
                query = query.Where(e =>
                    e.IdParticipacionNavigation
                        .IdProcesoNavigation
                        .IdVacanteNavigation
                        .IdCliente
                        == idCliente.Value);
            }


            // =========================
            // MODALIDAD
            // =========================

            if (!string.IsNullOrWhiteSpace(modalidad))
            {
                query = query.Where(e =>
                    e.Modalidad == modalidad);
            }


            // =========================
            // ESTADO
            // =========================

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(e =>
                    e.Estado == estado);
            }


            // =========================
            // RESULTADO
            // =========================

            if (!string.IsNullOrWhiteSpace(resultado))
            {
                query = query.Where(e =>
                    e.Resultado == resultado);
            }


            // =========================
            // FECHA DESDE
            // =========================

            if (fechaDesde.HasValue)
            {
                query = query.Where(e =>
                    e.FechaEntrevista >= fechaDesde.Value);
            }


            // =========================
            // FECHA HASTA
            // =========================

            if (fechaHasta.HasValue)
            {
                query = query.Where(e =>
                    e.FechaEntrevista <= fechaHasta.Value);
            }


            // =========================
            // TOTAL
            // =========================

            int totalRegistros =
                await query.CountAsync();


            // =========================
            // PAGINACIÓN
            // =========================

            var entrevistas =
                await query
                    .OrderByDescending(e => e.FechaEntrevista)
                    .ThenByDescending(e => e.HoraEntrevista)
                    .ThenByDescending(e => e.IdEntrevista)
                    .Skip((pagina - 1) * tamanoPagina)
                    .Take(tamanoPagina)
                    .ToListAsync();


            return (
                entrevistas,
                totalRegistros
            );
        }
    }
}