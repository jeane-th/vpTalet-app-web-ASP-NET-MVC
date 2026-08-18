using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using vpTalent.Data;
using vpTalent.Dtos;
using vpTalent.Models;

namespace vpTalent.Repositories
{
    public class ProcesoRepository
    {
        private readonly AppDbContext _appDbContext;

        public ProcesoRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }


        // =========================================================
        // REGISTRAR PROCESO
        // =========================================================

        public async Task saveProceso(
            RegisterProcesoDto dto,
            string codigo)
        {
            var parametros = new[]
            {
                new SqlParameter("@codigo", codigo),

                new SqlParameter(
                    "@idVacante",
                    dto.idVacante),

                new SqlParameter(
                    "@idUsuario",
                    dto.idUsuario),

                new SqlParameter(
                    "@fechaLimite",
                    dto.fechaLimite),

                new SqlParameter(
                    "@cantidadCandidatosTerna",
                    dto.cantidadCandidatosTerna)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC RegistrarProceso " +
                    "@codigo, " +
                    "@idVacante, " +
                    "@idUsuario, " +
                    "@fechaLimite, " +
                    "@cantidadCandidatosTerna",
                    parametros);
        }


        // =========================================================
        // ACTUALIZAR PROCESO
        // =========================================================

        public async Task updateProceso(
            RegisterProcesoDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter(
                    "@idProceso",
                    dto.idProceso),

                new SqlParameter(
                    "@idUsuario",
                    dto.idUsuario),

                new SqlParameter(
                    "@fechaLimite",
                    dto.fechaLimite),

                new SqlParameter(
                    "@cantidadCandidatosTerna",
                    dto.cantidadCandidatosTerna)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActualizarProceso " +
                    "@idProceso, " +
                    "@idUsuario, " +
                    "@fechaLimite, " +
                    "@cantidadCandidatosTerna",
                    parametros);
        }


        // =========================================================
        // OBTENER PROCESO POR ID
        // =========================================================

        public async Task<Proceso?> getProcesoById(
            int id)
        {
            return await _appDbContext.Procesos
                .FindAsync(id);
        }


        // =========================================================
        // OBTENER PROCESO PARA GESTIONAR
        // =========================================================

        public async Task<Proceso?> getProcesoParaGestionar(int idProceso)
        {
            return await _appDbContext.Procesos
                .AsNoTracking()
                .Include(p => p.IdVacanteNavigation)
                    .ThenInclude(v => v.IdClienteNavigation)
                .Include(p => p.IdUsuarioNavigation)
                .Include(p => p.ParticipacionProcesos)
                    .ThenInclude(pp => pp.IdPostulanteNavigation)
                .Include(p => p.ParticipacionProcesos)
                    .ThenInclude(pp => pp.Entrevista)
                .FirstOrDefaultAsync(p =>
                    p.IdProceso == idProceso);
        }



        // =========================================================
        // LISTAR PROCESOS
        // =========================================================

        public IQueryable<Proceso> getAllProcesos()
        {
            return _appDbContext.Procesos
                .Include(p => p.IdVacanteNavigation)
                    .ThenInclude(v => v.IdClienteNavigation)
                .Include(p => p.IdUsuarioNavigation)
                .AsNoTracking();
        }
        // =========================================================
        // BUSCAR PROCESOS CON FILTROS Y PAGINACIÓN
        // =========================================================

        public async Task<(List<Proceso> procesos, int totalRegistros)> buscarProcesos(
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
            var query = _appDbContext.Procesos
                .Include(p => p.IdVacanteNavigation)
                    .ThenInclude(v => v.IdClienteNavigation)
                .Include(p => p.IdUsuarioNavigation)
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

                    p.IdVacanteNavigation.Codigo.Contains(texto) ||

                    p.IdVacanteNavigation.Cargo.Contains(texto) ||

                    p.IdVacanteNavigation.IdClienteNavigation.RazonSocial.Contains(texto) ||

                    p.IdUsuarioNavigation.Nombre.Contains(texto) ||

                    p.IdUsuarioNavigation.Apellido.Contains(texto));
            }


            // =========================
            // FILTRO POR CLIENTE
            // =========================

            if (idCliente.HasValue)
            {
                query = query.Where(p =>
                    p.IdVacanteNavigation.IdCliente ==
                    idCliente.Value);
            }


            // =========================
            // FILTRO POR VACANTE
            // =========================

            if (idVacante.HasValue)
            {
                query = query.Where(p =>
                    p.IdVacante == idVacante.Value);
            }


            // =========================
            // FILTRO POR RESPONSABLE
            // =========================

            if (idUsuario.HasValue)
            {
                query = query.Where(p =>
                    p.IdUsuario == idUsuario.Value);
            }


            // =========================
            // FILTRO POR ESTADO
            // =========================

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(p =>
                    p.Estado == estado);
            }


            // =========================
            // FILTRO FECHA DESDE
            // =========================

            if (fechaDesde.HasValue)
            {
                query = query.Where(p =>
                    p.FechaInicio >= fechaDesde.Value);
            }


            // =========================
            // FILTRO FECHA HASTA
            // =========================

            if (fechaHasta.HasValue)
            {
                query = query.Where(p =>
                    p.FechaInicio <= fechaHasta.Value);
            }


            // =========================
            // TOTAL DE REGISTROS
            // =========================

            int totalRegistros =
                await query.CountAsync();


            // =========================
            // PAGINACIÓN
            // =========================

            var procesos =
                await query
                    .OrderByDescending(p => p.FechaInicio)
                    .ThenByDescending(p => p.IdProceso)
                    .Skip((pagina - 1) * tamanoPagina)
                    .Take(tamanoPagina)
                    .ToListAsync();


            return (
                procesos,
                totalRegistros
            );
        }

        // =========================================================
        // OBTENER ÚLTIMO PROCESO
        // =========================================================

        public async Task<Proceso?> getUltimoProceso()
        {
            return await _appDbContext.Procesos
                .AsNoTracking()
                .OrderByDescending(p => p.IdProceso)
                .FirstOrDefaultAsync();
        }


        // =========================================================
        // VALIDAR SI LA VACANTE YA TIENE PROCESO
        // =========================================================

        public async Task<bool> existeProcesoPorVacante(
            int idVacante)
        {
            return await _appDbContext.Procesos
                .AsNoTracking()
                .AnyAsync(p =>
                    p.IdVacante == idVacante);
        }


        // =========================================================
        // CERRAR PROCESO
        // =========================================================

        public async Task cerrarProceso(
            int idProceso,
            string motivoCierre)
        {
            var parametros = new[]
            {
                new SqlParameter(
                    "@idProceso",
                    idProceso),

                new SqlParameter(
                    "@motivoCierre",
                    motivoCierre)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC CerrarProceso " +
                    "@idProceso, " +
                    "@motivoCierre",
                    parametros);
        }


        // =========================================================
        // CANCELAR PROCESO
        // =========================================================

        public async Task cancelarProceso(
            int idProceso,
            string motivoCierre)
        {
            var parametros = new[]
            {
                new SqlParameter(
                    "@idProceso",
                    idProceso),

                new SqlParameter(
                    "@motivoCierre",
                    motivoCierre)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC CancelarProceso " +
                    "@idProceso, " +
                    "@motivoCierre",
                    parametros);
        }
    }
}