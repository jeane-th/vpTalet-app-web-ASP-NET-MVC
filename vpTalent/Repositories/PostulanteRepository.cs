using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using vpTalent.Data;
using vpTalent.Dtos;
using vpTalent.Models;
using vpTalent.ViewModel;


namespace vpTalent.Repositories
{
    public class PostulanteRepository
    {
        private readonly AppDbContext _appDbContext;

        public PostulanteRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        // =========================
        // REGISTRAR POSTULANTE
        // =========================

        public async Task savePostulante(RegisterPostulanteDto dto, string codigo)
        {
            var parametros = new[]
            {
                new SqlParameter("@codigo", codigo),
                new SqlParameter("@dni", dto.dni),
                new SqlParameter("@nombre", dto.nombre),
                new SqlParameter("@apellido", dto.apellido),
                new SqlParameter("@email", dto.email),
                new SqlParameter("@telefono", dto.telefono),
                new SqlParameter("@profesion", dto.profesion),
                new SqlParameter("@experiencia", dto.experiencia),
                new SqlParameter("@rutaCv",
                    (object?)dto.rutaCv ?? DBNull.Value)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC RegistrarPostulante " +
                    "@codigo,@dni,@nombre,@apellido,@email," +
                    "@telefono,@profesion,@experiencia,@rutaCv",
                    parametros);
        }

        // =========================
        // ACTUALIZAR POSTULANTE
        // =========================

        public async Task updatePostulante(RegisterPostulanteDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter("@idPostulante", dto.idPostulante),
                new SqlParameter("@dni", dto.dni),
                new SqlParameter("@nombre", dto.nombre),
                new SqlParameter("@apellido", dto.apellido),
                new SqlParameter("@email", dto.email),
                new SqlParameter("@telefono", dto.telefono),
                new SqlParameter("@profesion", dto.profesion),
                new SqlParameter("@experiencia", dto.experiencia),
                new SqlParameter("@rutaCv",
                    (object?)dto.rutaCv ?? DBNull.Value)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActualizarPostulante " +
                    "@idPostulante,@dni,@nombre,@apellido,@email," +
                    "@telefono,@profesion,@experiencia,@rutaCv",
                    parametros);
        }

        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<Postulante?> getPostulanteById(int id)
        {
            return await _appDbContext.Postulantes
                .FindAsync(id);
        }

        // =========================
        // LISTAR POSTULANTES
        // =========================

        public IQueryable<Postulante> getAllPostulantes()
        {
            return _appDbContext.Postulantes
                .AsNoTracking();
        }
        // =========================================================
        // REPORTE DE POSTULANTES CON FILTROS Y PAGINACIÓN
        // =========================================================

        public async Task<(
            List<ReportePostulanteItemViewModel> postulantes,
            int totalRegistros)>
            buscarPostulantes(
                string? texto,
                string? estado,
                string? situacion,
                int pagina,
                int tamanoPagina)
        {
            var query = _appDbContext.Postulantes
                .AsNoTracking()
                .AsQueryable();


            // =========================
            // BUSCADOR DE TEXTO
            // =========================

            if (!string.IsNullOrWhiteSpace(texto))
            {
                texto = texto.Trim();

                query = query.Where(p =>
                    p.Codigo.Contains(texto) ||
                    p.Dni.Contains(texto) ||
                    p.Nombre.Contains(texto) ||
                    p.Apellido.Contains(texto) ||
                    p.Email.Contains(texto) ||
                    p.Telefono.Contains(texto) ||
                    p.Profesion.Contains(texto) ||
                    (p.Nombre + " " + p.Apellido).Contains(texto)
                );
            }


            // =========================
            // FILTRO ESTADO POSTULANTE
            // =========================

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(p =>
                    p.Estado == estado);
            }

            // =========================
            // FILTRO SITUACIÓN
            // =========================

            if (!string.IsNullOrWhiteSpace(situacion))
            {
                if (situacion == "SIN_PROCESO")
                {
                    query = query.Where(p =>
                        !p.ParticipacionProcesos.Any());
                }
                else if (situacion == "LIBRE")
                {
                    query = query.Where(p =>
                        p.ParticipacionProcesos
                            .OrderByDescending(pp =>
                                pp.FechaActualizacion)
                            .ThenByDescending(pp =>
                                pp.IdParticipacion)
                            .Select(pp => pp.Estado)
                            .FirstOrDefault() == "NO_INTERESADO"
                        ||
                        p.ParticipacionProcesos
                            .OrderByDescending(pp =>
                                pp.FechaActualizacion)
                            .ThenByDescending(pp =>
                                pp.IdParticipacion)
                            .Select(pp => pp.Estado)
                            .FirstOrDefault() == "NO_APTO"
                        ||
                        p.ParticipacionProcesos
                            .OrderByDescending(pp =>
                                pp.FechaActualizacion)
                            .ThenByDescending(pp =>
                                pp.IdParticipacion)
                            .Select(pp => pp.Estado)
                            .FirstOrDefault() == "NO_SELECCIONADO"
                        ||
                        p.ParticipacionProcesos
                            .OrderByDescending(pp =>
                                pp.FechaActualizacion)
                            .ThenByDescending(pp =>
                                pp.IdParticipacion)
                            .Select(pp => pp.Estado)
                            .FirstOrDefault() == "DESCARTADO"
                    );
                }
                else
                {
                    query = query.Where(p =>
                        p.ParticipacionProcesos
                            .OrderByDescending(pp =>
                                pp.FechaActualizacion)
                            .ThenByDescending(pp =>
                                pp.IdParticipacion)
                            .Select(pp => pp.Estado)
                            .FirstOrDefault()
                            == situacion);
                }
            }
            // =========================
            // TOTAL DE REGISTROS
            // =========================

            int totalRegistros =
                await query.CountAsync();


            // =========================
            // RESULTADOS
            // =========================

            var postulantes =
                await query
                    .OrderBy(p => p.Apellido)
                    .ThenBy(p => p.Nombre)
                    .ThenBy(p => p.IdPostulante)
                    .Select(p => new ReportePostulanteItemViewModel
                    {
                        Postulante = p,

                        Situacion =
                                    p.ParticipacionProcesos
                                        .OrderByDescending(pp =>
                                            pp.FechaActualizacion)
                                        .ThenByDescending(pp =>
                                            pp.IdParticipacion)
                                        .Select(pp => pp.Estado)
                                        .Select(estado =>
                                            estado == "NO_INTERESADO" ||
                                            estado == "NO_APTO" ||
                                            estado == "NO_SELECCIONADO" ||
                                            estado == "DESCARTADO"
                                                ? "LIBRE"
                                                : estado)
                                        .FirstOrDefault()
                                    ?? "SIN_PROCESO"
                    })
                    .Skip((pagina - 1) * tamanoPagina)
                    .Take(tamanoPagina)
                    .ToListAsync();


            return (
                postulantes,
                totalRegistros
            );
        }
        // =========================
        // OBTENER ÚLTIMO POSTULANTE
        // =========================

        public async Task<Postulante?> getUltimoPostulante()
        {
            return await _appDbContext.Postulantes
                .AsNoTracking()
                .OrderByDescending(p => p.IdPostulante)
                .FirstOrDefaultAsync();
        }

        // =========================
        // ACTIVAR POSTULANTE
        // =========================

        public async Task activarPostulante(int id)
        {
            var parametro = new SqlParameter("@idPostulante", id);

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActivarPostulante @idPostulante",
                    parametro);
        }

        // =========================
        // DESACTIVAR POSTULANTE
        // =========================

        public async Task desactivarPostulante(int id)
        {
            var parametro = new SqlParameter("@idPostulante", id);

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC DesactivarPostulante @idPostulante",
                    parametro);
        }

        // =========================
        // VALIDAR DNI - CREATE
        // =========================

        public async Task<bool> existeDni(string dni)
        {
            return await _appDbContext.Postulantes
                .AsNoTracking()
                .AnyAsync(p => p.Dni == dni);
        }

        // =========================
        // VALIDAR EMAIL - CREATE
        // =========================

        public async Task<bool> existeEmail(string email)
        {
            return await _appDbContext.Postulantes
                .AsNoTracking()
                .AnyAsync(p => p.Email == email);
        }

        // =========================
        // VALIDAR DNI - EDIT
        // Excluye al postulante actual
        // =========================

        public async Task<bool> existeDni(string dni, int idPostulante)
        {
            return await _appDbContext.Postulantes
                .AsNoTracking()
                .AnyAsync(p =>
                    p.Dni == dni &&
                    p.IdPostulante != idPostulante);
        }

        // =========================
        // VALIDAR EMAIL - EDIT
        // Excluye al postulante actual
        // =========================

        public async Task<bool> existeEmail(
            string email,
            int idPostulante)
        {
            return await _appDbContext.Postulantes
                .AsNoTracking()
                .AnyAsync(p =>
                    p.Email == email &&
                    p.IdPostulante != idPostulante);
        }
    }
}