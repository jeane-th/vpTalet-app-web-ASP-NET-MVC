using System.ComponentModel.DataAnnotations;
using vpTalent.Enums;

namespace vpTalent.Dtos
{
    public class RegisterParticipacionProcesoDto
    {
        public int idParticipacion { get; set; }

        [Required(ErrorMessage = "El proceso es obligatorio")]
        public int idProceso { get; set; }

        [Required(ErrorMessage = "El postulante es obligatorio")]
        public int idPostulante { get; set; }

        public EstadoParticipacionProceso estado { get; set; }

        [StringLength(1000,
            ErrorMessage = "La observación no puede superar los 1000 caracteres")]
        public string? observacion { get; set; }
    }
}