using System.ComponentModel.DataAnnotations;
using vpTalent.Enums;

namespace vpTalent.Dtos
{
    public class RegisterEntrevistaDto
    {

        public int idEntrevista { get; set; }

        [Required(ErrorMessage = "La participación es obligatoria")]
        public int idParticipacion { get; set; }

        [Required(ErrorMessage = "La fecha de entrevista es obligatoria")]
        public DateOnly fechaEntrevista { get; set; }

        [Required(ErrorMessage = "La hora de entrevista es obligatoria")]
        public TimeOnly horaEntrevista { get; set; }

        [Required(ErrorMessage = "La modalidad es obligatoria")]
        public ModalidadEntrevista modalidad { get; set; }
        public EstadoEntrevista estado { get; set; }
        public ResultadoEntrevista resultado { get; set; }

        [StringLength(
            1000,
            ErrorMessage = "La observación no puede superar los 1000 caracteres")]
        public string? observacion { get; set; }
    }
}