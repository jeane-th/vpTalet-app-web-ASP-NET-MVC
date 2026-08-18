using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using vpTalent.Data;
using vpTalent.Dtos;
using vpTalent.Models;

namespace vpTalent.Repositories
{
    public class VacanteRepository
    {
        private readonly AppDbContext _appDbContext;

        public VacanteRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        // =========================
        // REGISTRAR VACANTE
        // =========================

        public async Task saveVacante(RegisterVacanteDto dto, string codigo)
        {
            var parametros = new[]
            {
                new SqlParameter("@codigo", codigo),
                new SqlParameter("@cargo", dto.cargo),
                new SqlParameter("@descripcion", dto.descripcion),
                new SqlParameter("@perfil", (object?)dto.perfil ?? DBNull.Value),
                new SqlParameter("@cantidadVacantes", dto.cantidadVacantes!.Value),
                new SqlParameter("@modalidad", dto.modalidad!.Value.ToString()),
                new SqlParameter("@ubicacion", dto.ubicacion),
                new SqlParameter("@salarioMinimo", dto.salarioMinimo!.Value),
                new SqlParameter("@salarioMaximo", dto.salarioMaximo!.Value),
                new SqlParameter("@fechaLimite", dto.fechaLimite!.Value),
                new SqlParameter("@idCliente", dto.idCliente!.Value)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC RegistrarVacante " +
                    "@codigo,@cargo,@descripcion,@perfil," +
                    "@cantidadVacantes,@modalidad,@ubicacion," +
                    "@salarioMinimo,@salarioMaximo,@fechaLimite,@idCliente",
                    parametros);
        }

        // =========================
        // BUSCAR VACANTE POR ID
        // =========================

        public async Task<Vacante?> getVacanteById(int id)
        {
            return await _appDbContext.Vacantes
                .Include(v => v.IdClienteNavigation)
                .Include(v => v.Proceso)
                .FirstOrDefaultAsync(v => v.IdVacante == id);
        }


        // =========================
        // LISTAR VACANTES
        // =========================

        public IQueryable<Vacante> getAllVacantes()
        {
            return _appDbContext.Vacantes
                .Include(v => v.IdClienteNavigation)
                .AsNoTracking();
        }

        // =========================
        // VALIDAR CÓDIGO
        // =========================

        public async Task<Vacante?> getUltimaVacante()
        {
            return await _appDbContext.Vacantes
                .AsNoTracking()
                .OrderByDescending(v => v.IdVacante)
                .FirstOrDefaultAsync();
        }

        public async Task updateVacante(int id, RegisterVacanteDto dto)
        {
            var parametros = new[]
            {
        new SqlParameter("@idVacante", id),
        new SqlParameter("@cargo", dto.cargo),
        new SqlParameter("@descripcion", dto.descripcion),
        new SqlParameter("@perfil", (object?)dto.perfil ?? DBNull.Value),
        new SqlParameter("@cantidadVacantes", dto.cantidadVacantes),
        new SqlParameter("@modalidad", dto.modalidad.ToString()),
        new SqlParameter("@ubicacion", dto.ubicacion),
        new SqlParameter("@salarioMinimo", dto.salarioMinimo),
        new SqlParameter("@salarioMaximo", dto.salarioMaximo),
        new SqlParameter("@fechaLimite", dto.fechaLimite)
        };

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "EXEC ActualizarVacante " +
                "@idVacante,@cargo,@descripcion,@perfil," +
                "@cantidadVacantes,@modalidad,@ubicacion," +
                "@salarioMinimo,@salarioMaximo,@fechaLimite",
                parametros);
        }

        public async Task cancelarVacante(int id)
        {
            var parametro = new SqlParameter("@idVacante", id);

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "EXEC CancelarVacante @idVacante",
                parametro);
        }

        // =========================================================
        // BUSCAR VACANTES CON FILTROS Y PAGINACIÓN
        // =========================================================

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
            var query = _appDbContext.Vacantes
                .Include(v => v.IdClienteNavigation)
                .AsNoTracking()
                .AsQueryable();


            // =========================
            // BUSCADOR GENERAL
            // =========================

            if (!string.IsNullOrWhiteSpace(texto))
            {
                texto = texto.Trim();

                query = query.Where(v =>
                    v.Codigo.Contains(texto) ||

                    v.Cargo.Contains(texto) ||

                    v.Descripcion.Contains(texto) ||

                    (v.Perfil != null &&
                     v.Perfil.Contains(texto)) ||

                    v.Modalidad.Contains(texto) ||

                    v.Ubicacion.Contains(texto) ||

                    v.Estado.Contains(texto) ||

                    v.IdClienteNavigation.RazonSocial.Contains(texto) ||

                    v.IdClienteNavigation.Ruc.Contains(texto)
                );
            }


            // =========================
            // FILTRO POR CLIENTE
            // =========================

            if (idCliente.HasValue)
            {
                query = query.Where(v =>
                    v.IdCliente == idCliente.Value);
            }


            // =========================
            // FILTRO POR ESTADO
            // =========================

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(v =>
                    v.Estado == estado);
            }


            // =========================
            // FILTRO POR MODALIDAD
            // =========================

            if (!string.IsNullOrWhiteSpace(modalidad))
            {
                query = query.Where(v =>
                    v.Modalidad == modalidad);
            }


            // =========================
            // FILTRO VENCIMIENTO DESDE
            // =========================

            if (fechaDesde.HasValue)
            {
                query = query.Where(v =>
                    v.FechaLimite >= fechaDesde.Value);
            }


            // =========================
            // FILTRO VENCIMIENTO HASTA
            // =========================

            if (fechaHasta.HasValue)
            {
                query = query.Where(v =>
                    v.FechaLimite <= fechaHasta.Value);
            }


            // =========================
            // TOTAL REGISTROS
            // =========================

            int totalRegistros =
                await query.CountAsync();


            // =========================
            // PAGINACIÓN
            // =========================

            var vacantes =
                await query
                    .OrderByDescending(v => v.FechaSolicitud)
                    .ThenByDescending(v => v.IdVacante)
                    .Skip((pagina - 1) * tamanoPagina)
                    .Take(tamanoPagina)
                    .ToListAsync();


            return (
                vacantes,
                totalRegistros
            );
        }
    }
}