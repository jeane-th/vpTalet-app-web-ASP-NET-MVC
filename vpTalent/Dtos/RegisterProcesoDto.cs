using System.ComponentModel.DataAnnotations;

namespace vpTalent.Dtos
{
    public class RegisterProcesoDto
    {
        public int idProceso { get; set; }

        [Required(ErrorMessage = "La vacante es obligatoria")]
        public int idVacante { get; set; }

        [Required(ErrorMessage = "El responsable es obligatorio")]
        public int idUsuario { get; set; }

        [Required(ErrorMessage = "La fecha límite es obligatoria")]
        public DateOnly fechaLimite { get; set; }

        [Required(ErrorMessage = "La cantidad de candidatos para la terna es obligatoria")]
        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad de candidatos para la terna debe ser mayor que cero")]
        public int cantidadCandidatosTerna { get; set; }
    }
}