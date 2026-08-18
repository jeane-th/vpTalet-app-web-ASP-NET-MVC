using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using vpTalent.Data;
using vpTalent.Dtos;
using vpTalent.Models;
using vpTalent.ViewModel;

namespace vpTalent.Repositories
{
    public class ClienteRepository
    {
        private readonly AppDbContext _appDbContext;

        public ClienteRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        // =========================
        // REGISTRAR CLIENTE
        // =========================

        public async Task saveCliente(RegisterClienteDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter("@codigo", dto.codigo),
                new SqlParameter("@razonSocial", dto.razonSocial),
                new SqlParameter("@ruc", dto.ruc),
                new SqlParameter("@contacto", dto.contacto),
                new SqlParameter("@cargoContacto", dto.cargoContacto),
                new SqlParameter("@email", dto.email),
                new SqlParameter("@telefono", dto.telefono)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC RegistrarCliente " +
                    "@codigo,@razonSocial,@ruc,@contacto," +
                    "@cargoContacto,@email,@telefono",
                    parametros);
        }

        // =========================
        // ACTUALIZAR CLIENTE
        // =========================

        public async Task updateCliente(RegisterClienteDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter("@idCliente", dto.idCliente),
                new SqlParameter("@razonSocial", dto.razonSocial),
                new SqlParameter("@ruc", dto.ruc),
                new SqlParameter("@contacto", dto.contacto),
                new SqlParameter("@cargoContacto", dto.cargoContacto),
                new SqlParameter("@email", dto.email),
                new SqlParameter("@telefono", dto.telefono)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActualizarCliente " +
                    "@idCliente,@razonSocial,@ruc," +
                    "@contacto,@cargoContacto,@email,@telefono",
                    parametros);
        }

        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<Cliente> getClienteById(int id)
        {
            return await _appDbContext.Clientes.FindAsync(id);
        }



        // =========================
        // OBTENER CLIENTES POR ID CON VACANTES
        // =========================

        public async Task<Cliente> getClienteByIdConVacantes(int id)
        {
            return await _appDbContext.Clientes
                .Include(c => c.Vacantes)
                .FirstOrDefaultAsync(c => c.IdCliente == id);
        }


        // =========================
        // LISTAR CLIENTES
        // =========================

        public IQueryable<Cliente> getAllClientes()
        {
            return _appDbContext.Clientes
                .AsNoTracking();
        }

        // =========================================================
        // REPORTE DE CLIENTES CON FILTROS Y PAGINACIÓN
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
            var query = _appDbContext.Clientes
                .AsNoTracking()
                .AsQueryable();


            // =========================
            // BUSCADOR GENERAL
            // =========================

            if (!string.IsNullOrWhiteSpace(texto))
            {
                texto = texto.Trim();

                query = query.Where(c =>
                    c.Codigo.Contains(texto) ||
                    c.RazonSocial.Contains(texto) ||
                    c.Ruc.Contains(texto) ||
                    c.Contacto.Contains(texto) ||
                    c.CargoContacto.Contains(texto) ||
                    c.Email.Contains(texto) ||
                    c.Telefono.Contains(texto) ||
                    c.Estado.Contains(texto)
                );
            }


            // =========================
            // FILTRO ESTADO
            // =========================

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(c =>
                    c.Estado == estado);
            }


            // =========================
            // TOTAL DE REGISTROS
            // =========================

            int totalRegistros =
                await query.CountAsync();


            // =========================
            // RESULTADOS PAGINADOS
            // =========================

            var clientes =
                await query
                    .OrderBy(c => c.RazonSocial)
                    .ThenBy(c => c.IdCliente)
                    .Skip((pagina - 1) * tamanoPagina)
                    .Take(tamanoPagina)
                    .ToListAsync();


            return (
                clientes,
                totalRegistros
            );
        }

        // =========================
        // ACTIVAR CLIENTE
        // =========================

        public async Task activarCliente(int id)
        {
            var parametros = new[]
            {
                new SqlParameter("@idCliente", id)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActivarCliente @idCliente",
                    parametros);
        }

        // =========================
        // DESACTIVAR CLIENTE
        // =========================

        public async Task desactivarCliente(int id)
        {
            var parametros = new[]
            {
                new SqlParameter("@idCliente", id)
            };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC DesactivarCliente @idCliente",
                    parametros);
        }

        // =========================
        // VALIDAR RUC - CREATE
        // =========================

        public async Task<bool> existeRuc(string ruc)
        {
            return await _appDbContext.Clientes
                .AsNoTracking()
                .AnyAsync(c => c.Ruc == ruc);
        }

        // =========================
        // VALIDAR EMAIL - CREATE
        // =========================

        public async Task<bool> existeEmail(string email)
        {
            return await _appDbContext.Clientes
                .AsNoTracking()
                .AnyAsync(c => c.Email == email);
        }

        // =========================
        // VALIDAR RUC - EDIT
        // =========================

        public async Task<bool> existeRuc(string ruc, int idCliente)
        {
            return await _appDbContext.Clientes
                .AsNoTracking()
                .AnyAsync(c =>
                    c.Ruc == ruc &&
                    c.IdCliente != idCliente);
        }

        // =========================
        // VALIDAR EMAIL - EDIT
        // =========================

        public async Task<bool> existeEmail(string email, int idCliente)
        {
            return await _appDbContext.Clientes
                .AsNoTracking()
                .AnyAsync(c =>
                    c.Email == email &&
                    c.IdCliente != idCliente);
        }
    }
}