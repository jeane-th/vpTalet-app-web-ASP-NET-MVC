using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using vpTalent.Data;
using vpTalent.Dtos;
using vpTalent.Enums;
using vpTalent.Models;

namespace vpTalent.Repositories
{
    public class ParticipacionProcesoRepository
    {
        private readonly AppDbContext _appDbContext;

        public ParticipacionProcesoRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        // =========================
        // REGISTRAR PARTICIPACIÓN
        // =========================

        public async Task saveParticipacionProceso(
            RegisterParticipacionProcesoDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter(
                    "@idProceso",
                    dto.idProceso),

                new SqlParameter(
                    "@idPostulante",
                    dto.idPostulante),

                new SqlParameter(
                    "@observacion",
                    (object?)dto.observacion ?? DBNull.Value)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC RegistrarParticipacionProceso " +
                    "@idProceso,@idPostulante,@observacion",
                    parametros);
        }

        // =========================
        // ACTUALIZAR PARTICIPACIÓN
        // =========================

        public async Task updateParticipacionProceso(
            RegisterParticipacionProcesoDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter(
                    "@idParticipacion",
                    dto.idParticipacion),

                new SqlParameter(
                    "@estado",
                    dto.estado.ToString()),

                new SqlParameter(
                    "@observacion",
                    (object?)dto.observacion ?? DBNull.Value)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActualizarParticipacionProceso " +
                    "@idParticipacion,@estado,@observacion",
                    parametros);
        }

        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<ParticipacionProceso?> getParticipacionProcesoById(
            int id)
        {
            return await _appDbContext.ParticipacionProcesos
                .FindAsync(id);
        }

        // =========================
        // LISTAR PARTICIPACIONES
        // =========================

        public IQueryable<ParticipacionProceso>
            getAllParticipacionesProceso()
        {
            return _appDbContext.ParticipacionProcesos
                .AsNoTracking();
        }

        // =========================
        // OBTENER ÚLTIMA PARTICIPACIÓN
        // =========================

        public async Task<ParticipacionProceso?>
            getUltimaParticipacionProceso()
        {
            return await _appDbContext.ParticipacionProcesos
                .AsNoTracking()
                .OrderByDescending(p => p.IdParticipacion)
                .FirstOrDefaultAsync();
        }

        // =========================
        // VALIDAR PARTICIPACIÓN
        // =========================

        public async Task<bool> existeParticipacion(
            int idProceso,
            int idPostulante)
        {
            return await _appDbContext.ParticipacionProcesos
                .AsNoTracking()
                .AnyAsync(p =>
                    p.IdProceso == idProceso &&
                    p.IdPostulante == idPostulante);
        }

        // =========================
        // POSTULANTES DISPONIBLES
        // =========================

        public async Task<List<CandidatoDisponibleDto>> getPostulantesDisponibles(
            int idProceso,
            string? buscar = null)
        {
            var consulta = _appDbContext.Postulantes
                .AsNoTracking()
                .Where(p =>
                    p.Estado == EstadoPostulante.ACTIVO.ToString() &&
                    !_appDbContext.ParticipacionProcesos
                        .Any(pp =>
                            pp.IdProceso == idProceso &&
                            pp.IdPostulante == p.IdPostulante));

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();

                consulta = consulta.Where(p =>
                    p.Nombre.Contains(buscar) ||
                    p.Apellido.Contains(buscar) ||
                    p.Dni.Contains(buscar) ||
                    p.Profesion.Contains(buscar));
            }

            return await consulta
                .OrderBy(p => p.Apellido)
                .ThenBy(p => p.Nombre)
                .Select(p => new CandidatoDisponibleDto
                {
                    IdPostulante = p.IdPostulante,
                    Nombre = p.Nombre,
                    Apellido = p.Apellido,
                    Profesion = p.Profesion
                })
                .ToListAsync();
        }

        // =========================
        // DETALLE DEL CANDIDATO
        // =========================

        public async Task<Postulante?> getCandidatoDetalle(
            int idPostulante)
        {
            return await _appDbContext.Postulantes
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.IdPostulante == idPostulante);
        }

        // =========================
        // MARCAR NO INTERESADO
        // =========================

        public async Task marcarNoInteresado(
            int idParticipacion,
            string? observacion)
        {
            var parametros = new[]
            {
        new SqlParameter(
            "@idParticipacion",
            idParticipacion),

        new SqlParameter(
            "@observacion",
            (object?)observacion ?? DBNull.Value)
    };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC MarcarNoInteresado " +
                    "@idParticipacion,@observacion",
                    parametros);
        }

        // =========================
        // AGREGAR A TERNA
        // =========================

        public async Task agregarATerna(
            int idParticipacion,
            string? observacion)
        {
            var parametros = new[]
            {
        new SqlParameter(
            "@idParticipacion",
            idParticipacion),

        new SqlParameter(
            "@observacion",
            (object?)observacion ?? DBNull.Value)
    };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC AgregarATerna " +
                    "@idParticipacion,@observacion",
                    parametros);
        }

        // =========================
        // MARCAR NO SELECCIONADO
        // =========================

        public async Task marcarNoSeleccionado(
            int idParticipacion,
            string? observacion)
        {
            var parametros = new[]
            {
        new SqlParameter(
            "@idParticipacion",
            idParticipacion),

        new SqlParameter(
            "@observacion",
            (object?)observacion ?? DBNull.Value)
    };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC MarcarNoSeleccionado " +
                    "@idParticipacion,@observacion",
                    parametros);
        }

        // =========================
        // MARCAR CONTRATADO
        // =========================

        public async Task marcarContratado(
            int idParticipacion,
            string? observacion)
        {
            var parametros = new[]
            {
        new SqlParameter(
            "@idParticipacion",
            idParticipacion),

        new SqlParameter(
            "@observacion",
            (object?)observacion ?? DBNull.Value)
    };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC MarcarContratado " +
                    "@idParticipacion,@observacion",
                    parametros);
        }


        // =========================
        // DESCARTAR CANDIDATO
        // =========================

        public async Task descartarCandidato(
            int idParticipacion)
        {
            var parametro =
                new SqlParameter(
                    "@idParticipacion",
                    idParticipacion);

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC DescartarCandidato " +
                    "@idParticipacion",
                    parametro);
        }
        // =========================
        // Listar participaciones por idPostulante
        // =========================

        public async Task<List<ParticipacionProceso>>
            getParticipacionesByPostulante(int idPostulante)
        {
            return await _appDbContext.ParticipacionProcesos
                .AsNoTracking()
                .Where(p =>
                    p.IdPostulante == idPostulante)

                .Include(p => p.IdProcesoNavigation)
                    .ThenInclude(pr => pr.IdVacanteNavigation)
                        .ThenInclude(v => v.IdClienteNavigation)

                .Include(p => p.Entrevista)

                .OrderByDescending(p => p.FechaRegistro)
                .ThenByDescending(p => p.IdParticipacion)

                .ToListAsync();
        }
    }
}