using System.ComponentModel.DataAnnotations;
using vpTalent.Enums;

namespace vpTalent.Dtos
{
    public class RealizarEntrevistaDto
    {
        // =========================================================
        // ENTREVISTA
        // =========================================================

        public int idEntrevista { get; set; }

        public int idParticipacion { get; set; }

        public bool modoEdicion { get; set; }


        // =========================================================
        // DATOS DEL CANDIDATO
        // =========================================================

        public int idPostulante { get; set; }

        public string codigoPostulante { get; set; } = string.Empty;

        public string nombrePostulante { get; set; } = string.Empty;

        public string dni { get; set; } = string.Empty;

        public string email { get; set; } = string.Empty;

        public string telefono { get; set; } = string.Empty;

        public string profesion { get; set; } = string.Empty;

        public string experiencia { get; set; } = string.Empty;


        // =========================================================
        // DATOS DE LA ENTREVISTA PROGRAMADA
        // =========================================================

        public DateOnly fechaEntrevista { get; set; }

        public TimeOnly horaEntrevista { get; set; }

        public ModalidadEntrevista modalidad { get; set; }

        public string? observacion { get; set; }


        // =========================================================
        // COMENTARIOS DE LA ENTREVISTA
        // =========================================================

        [Required(
            ErrorMessage = "Debe registrar los comentarios de la entrevista")]
        [StringLength(
            2000,
            ErrorMessage = "Los comentarios no pueden superar los 2000 caracteres"
        )]
        public string? comentarioResultado { get; set; }

        // =========================================================
        // DATOS DE LA VACANTE
        // =========================================================

        public string codigoVacante { get; set; } = string.Empty;

        public string cargo { get; set; } = string.Empty;

        public string descripcionVacante { get; set; } = string.Empty;

        public string? perfil { get; set; }

        public int cantidadVacantes { get; set; }

        public int cantidadCubiertas { get; set; }

        public string modalidadVacante { get; set; } = string.Empty;

        public string ubicacion { get; set; } = string.Empty;

        public decimal salarioMinimo { get; set; }

        public decimal salarioMaximo { get; set; }

        public DateOnly fechaSolicitud { get; set; }

        public DateOnly fechaLimiteVacante { get; set; }

        public string estadoVacante { get; set; } = string.Empty;


        // =========================================================
        // CLIENTE
        // =========================================================

        public string cliente { get; set; } = string.Empty;
    }
}