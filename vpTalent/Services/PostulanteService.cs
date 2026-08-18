using vpTalent.Dtos;
using vpTalent.Models;
using vpTalent.Repositories;
using vpTalent.ViewModel;

namespace vpTalent.Services
{
    public class PostulanteService
    {
        private readonly PostulanteRepository _postulanteRepository;

        public PostulanteService(PostulanteRepository postulanteRepository)
        {
            _postulanteRepository = postulanteRepository;
        }

        // =========================
        // REGISTRAR POSTULANTE
        // =========================

        public async Task savePostulante(RegisterPostulanteDto dto)
        {
            // Validar DNI duplicado
            if (await _postulanteRepository.existeDni(dto.dni!))
            {
                throw new Exception("El DNI ya está registrado.");
            }

            // Validar email duplicado
            if (await _postulanteRepository.existeEmail(dto.email!))
            {
                throw new Exception("El email ya está registrado.");
            }

            // Generar código
            var ultimoPostulante = await _postulanteRepository
                .getUltimoPostulante();

            int siguienteNumero = 1;

            if (ultimoPostulante != null &&
                !string.IsNullOrEmpty(ultimoPostulante.Codigo))
            {
                string numero = ultimoPostulante.Codigo
                    .Replace("POS-", "");

                if (int.TryParse(numero, out int ultimoNumero))
                {
                    siguienteNumero = ultimoNumero + 1;
                }
            }

            string codigo = $"POS-{siguienteNumero:D5}";

            await _postulanteRepository
                .savePostulante(dto, codigo);
        }

        // =========================
        // ACTUALIZAR POSTULANTE
        // =========================

        public async Task updatePostulante(RegisterPostulanteDto dto)
        {
            var postulante = await _postulanteRepository
                .getPostulanteById(dto.idPostulante);

            if (postulante == null)
            {
                throw new Exception("El postulante no existe.");
            }

            // Validar DNI duplicado
            if (await _postulanteRepository
                .existeDni(dto.dni!, dto.idPostulante))
            {
                throw new Exception("El DNI ya está registrado por otro postulante.");
            }

            // Validar email duplicado
            if (await _postulanteRepository
                .existeEmail(dto.email!, dto.idPostulante))
            {
                throw new Exception("El email ya está registrado por otro postulante.");
            }

            await _postulanteRepository
                .updatePostulante(dto);
        }

        // =========================
        // BUSCAR POR ID
        // =========================

        public async Task<Postulante?> getPostulanteById(int id)
        {
            return await _postulanteRepository
                .getPostulanteById(id);
        }

        // =========================
        // LISTAR POSTULANTES
        // =========================

        public IQueryable<Postulante> getAllPostulantes()
        {
            return _postulanteRepository
                .getAllPostulantes();
        }
        // =========================================================
        // REPORTE DE POSTULANTES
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
            return await _postulanteRepository
                .buscarPostulantes(
                    texto,
                    estado,
                    situacion,
                    pagina,
                    tamanoPagina);
        }
        // =========================
        // ACTIVAR POSTULANTE
        // =========================

        public async Task activarPostulante(int id)
        {
            var postulante = await _postulanteRepository
                .getPostulanteById(id);

            if (postulante == null)
            {
                throw new Exception("El postulante no existe.");
            }

            await _postulanteRepository
                .activarPostulante(id);
        }

        // =========================
        // DESACTIVAR POSTULANTE
        // =========================

        public async Task desactivarPostulante(int id)
        {
            var postulante = await _postulanteRepository
                .getPostulanteById(id);

            if (postulante == null)
            {
                throw new Exception("El postulante no existe.");
            }

            await _postulanteRepository
                .desactivarPostulante(id);
        }

        // =========================
        // VALIDAR DNI - CREATE
        // =========================

        public async Task<bool> existeDni(string dni)
        {
            return await _postulanteRepository
                .existeDni(dni);
        }

        // =========================
        // VALIDAR EMAIL - CREATE
        // =========================

        public async Task<bool> existeEmail(string email)
        {
            return await _postulanteRepository
                .existeEmail(email);
        }

        // =========================
        // VALIDAR DNI - EDIT
        // =========================

        public async Task<bool> existeDni(
            string dni,
            int idPostulante)
        {
            return await _postulanteRepository
                .existeDni(dni, idPostulante);
        }

        // =========================
        // VALIDAR EMAIL - EDIT
        // =========================

        public async Task<bool> existeEmail(
            string email,
            int idPostulante)
        {
            return await _postulanteRepository
                .existeEmail(email, idPostulante);
        }
    }
}