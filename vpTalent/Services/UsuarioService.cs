using vpTalent.Dtos;
using vpTalent.Models;
using vpTalent.Repositories;

namespace vpTalent.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _usuarioRepository;

        public UsuarioService(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        // =========================
        // REGISTRAR USUARIO
        // =========================

        public async Task saveUsuario(RegisterUsuarioDto dto)
        {
            // Validar email duplicado
            if (await _usuarioRepository.existeEmail(dto.email!))
            {
                throw new Exception("El email ya está registrado.");
            }

            // Generar código
            var ultimoUsuario = await _usuarioRepository.getUltimoUsuario();

            int siguienteNumero = 1;

            if (ultimoUsuario != null &&
                !string.IsNullOrEmpty(ultimoUsuario.Codigo))
            {
                string numero = ultimoUsuario.Codigo.Replace("USR-", "");

                if (int.TryParse(numero, out int ultimoNumero))
                {
                    siguienteNumero = ultimoNumero + 1;
                }
            }

            dto.codigo = $"USR-{siguienteNumero:D5}";

            await _usuarioRepository.saveUsuario(dto);
        }

        // =========================
        // ACTUALIZAR USUARIO
        // =========================

        public async Task updateUsuario(RegisterUsuarioDto dto)
        {
            await _usuarioRepository.updateUsuario(dto);
        }


        // =========================
        // OBTENER USUARIO
        // =========================

        public async Task<Usuario?> getUsuarioById(int id)
        {
            return await _usuarioRepository
                .getUsuarioById(id);
        }

        // =========================
        // LISTAR USUARIOS
        // =========================

        public IQueryable<Usuario> getAllUsuarios()
        {
            return _usuarioRepository
                .getAllUsuarios();
        }
        // =========================
        // BUSCAR USUARIOS
        // =========================

        public async Task<(List<Usuario> usuarios, int totalRegistros)>
            buscarUsuarios(
                string? texto,
                string? estado,
                string? rol,
                int pagina,
                int tamanoPagina)
        {
            return await _usuarioRepository
                .buscarUsuarios(
                    texto,
                    estado,
                    rol,
                    pagina,
                    tamanoPagina);
        }
        // =========================
        // ACTIVAR USUARIO
        // =========================

        public async Task activarUsuario(int id)
        {
            var usuario = await _usuarioRepository
                .getUsuarioById(id);

            if (usuario == null)
            {
                throw new Exception("El usuario no existe.");
            }

            await _usuarioRepository.activarUsuario(id);
        }

        // =========================
        // DESACTIVAR USUARIO
        // =========================

        public async Task desactivarUsuario(int id)
        {
            var usuario = await _usuarioRepository
                .getUsuarioById(id);

            if (usuario == null)
            {
                throw new Exception("El usuario no existe.");
            }

            await _usuarioRepository.desactivarUsuario(id);
        }


        // =========================
        // VALIDAR EMAIL - EDIT
        // =========================

        public async Task<bool> existeEmail(string email, int idUsuario)
        {
            return await _usuarioRepository.existeEmail(email, idUsuario);
        }

        // =========================
        // VALIDAR LOGIN
        // =========================

        public async Task<Usuario?> validarLogin(
            string email,
            string password)
        {
            return await _usuarioRepository
                .validarLogin(email, password);
        }
    }
}

