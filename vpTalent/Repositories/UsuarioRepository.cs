using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using vpTalent.Data;
using vpTalent.Dtos;
using vpTalent.Models;
using vpTalent.ViewModel;
using System.Security.Cryptography;
using System.Text;


namespace vpTalent.Repositories
{
    public class UsuarioRepository
    {
        private readonly AppDbContext _appDbContext;

        public UsuarioRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        // =========================
        // REGISTRAR USUARIO
        // =========================
        private string generarHash(string password)
        {
            using var sha256 = SHA256.Create();

            byte[] bytes = Encoding.UTF8.GetBytes(password);

            byte[] hash = sha256.ComputeHash(bytes);

            return Convert.ToHexString(hash);
        }
        public async Task saveUsuario(RegisterUsuarioDto dto)
        {
            var passwordHash = generarHash(dto.password ?? "");

            var parametros = new[]
            {
        new SqlParameter("@codigo", dto.codigo ?? ""),
        new SqlParameter("@nombre", dto.nombre ?? ""),
        new SqlParameter("@apellido", dto.apellido ?? ""),
        new SqlParameter("@email", dto.email ?? ""),
        new SqlParameter("@passwordHash", passwordHash),
        new SqlParameter("@rol", dto.rol!.Value.ToString())
    };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC RegistrarUsuario " +
                    "@codigo,@nombre,@apellido," +
                    "@email,@passwordHash,@rol",
                    parametros);
        }
        // =========================
        // ACTUALIZAR USUARIO
        // =========================

        public async Task updateUsuario(RegisterUsuarioDto dto)
        {
            var usuario = await _appDbContext.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.IdUsuario == dto.idUsuario);

            if (usuario == null)
            {
                throw new Exception("El usuario no existe.");
            }

            // Mantener la contraseña actual
            var passwordHash = usuario.PasswordHash;

            // Si se ingresó una nueva contraseña,
            // generar un nuevo hash
            if (!string.IsNullOrWhiteSpace(dto.password))
            {
                passwordHash = generarHash(dto.password);
            }

            var parametros = new[]
            {
        new SqlParameter("@idUsuario", dto.idUsuario),
        new SqlParameter("@nombre", dto.nombre),
        new SqlParameter("@apellido", dto.apellido),
        new SqlParameter("@email", dto.email),
        new SqlParameter("@passwordHash", passwordHash),
        new SqlParameter("@rol", dto.rol!.Value.ToString())
    };

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActualizarUsuario " +
                    "@idUsuario,@nombre,@apellido," +
                    "@email,@passwordHash,@rol",
                    parametros);
        }
        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<Usuario?> getUsuarioById(int id)
        {
            return await _appDbContext.Usuarios
                .FindAsync(id);
        }

        // =========================
        // LISTAR USUARIOS
        // =========================

        public IQueryable<Usuario> getAllUsuarios()
        {
            return _appDbContext.Usuarios
                .AsNoTracking();
        }


        // =========================
        // OBTENER ÚLTIMO USUARIO
        // =========================

        public async Task<Usuario?> getUltimoUsuario()
        {
            return await _appDbContext.Usuarios
                .AsNoTracking()
                .OrderByDescending(u => u.IdUsuario)
                .FirstOrDefaultAsync();
        }

        // =========================
        // ACTIVAR USUARIO
        // =========================

        public async Task activarUsuario(int id)
        {
            var parametro = new SqlParameter("@idUsuario", id);

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC ActivarUsuario @idUsuario",
                    parametro);
        }

        // =========================
        // DESACTIVAR USUARIO
        // =========================

        public async Task desactivarUsuario(int id)
        {
            var parametro = new SqlParameter("@idUsuario", id);

            await _appDbContext.Database
                .ExecuteSqlRawAsync(
                    "EXEC DesactivarUsuario @idUsuario",
                    parametro);
        }

        // =========================
        // VALIDAR EMAIL - CREATE
        // =========================

        public async Task<bool> existeEmail(string email)
        {
            return await _appDbContext.Usuarios
                .AsNoTracking()
                .AnyAsync(u => u.Email == email);
        }

        // =========================
        // VALIDAR EMAIL - EDIT
        // Excluye al usuario actual
        // =========================

        public async Task<bool> existeEmail(string email, int idUsuario)
        {
            return await _appDbContext.Usuarios
                .AsNoTracking()
                .AnyAsync(u =>
                    u.Email == email &&
                    u.IdUsuario != idUsuario);
        }
        // =========================================================
        // BUSCAR USUARIOS CON FILTROS Y PAGINACIÓN
        // =========================================================

        public async Task<(List<Usuario> usuarios, int totalRegistros)>
            buscarUsuarios(
                string? texto,
                string? estado,
                string? rol,
                int pagina,
                int tamanoPagina)
        {
            var query = _appDbContext.Usuarios
                .AsNoTracking()
                .AsQueryable();


            // =========================
            // BUSCADOR GENERAL
            // =========================

            if (!string.IsNullOrWhiteSpace(texto))
            {
                texto = texto.Trim();

                query = query.Where(u =>

                    u.Codigo.Contains(texto) ||

                    u.Nombre.Contains(texto) ||

                    u.Apellido.Contains(texto) ||

                    u.Email.Contains(texto) ||

                    u.Rol.Contains(texto) ||

                    u.Estado.Contains(texto)
                );
            }


            // =========================
            // FILTRO POR ESTADO
            // =========================

            if (!string.IsNullOrWhiteSpace(estado))
            {
                query = query.Where(u =>
                    u.Estado == estado);
            }


            // =========================
            // FILTRO POR ROL
            // =========================

            if (!string.IsNullOrWhiteSpace(rol))
            {
                query = query.Where(u =>
                    u.Rol == rol);
            }


            // =========================
            // TOTAL REGISTROS
            // =========================

            int totalRegistros =
                await query.CountAsync();


            // =========================
            // PAGINACIÓN
            // =========================

            var usuarios =
                await query
                    .OrderBy(u => u.Apellido)
                    .ThenBy(u => u.Nombre)
                    .ThenBy(u => u.IdUsuario)
                    .Skip((pagina - 1) * tamanoPagina)
                    .Take(tamanoPagina)
                    .ToListAsync();


            return (
                usuarios,
                totalRegistros
            );
        }
        // =========================
        // VALIDAR LOGIN
        // =========================

        public async Task<Usuario?> validarLogin(
            string email,
            string password)
        {
            var passwordHash = generarHash(password);

            return await _appDbContext.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Email == email &&
                    u.PasswordHash == passwordHash &&
                    u.Estado == "ACTIVO");
        }
    }
}