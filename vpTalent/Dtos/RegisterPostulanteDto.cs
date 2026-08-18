using System.ComponentModel.DataAnnotations;
using vpTalent.Enums;

namespace vpTalent.Dtos
{
    public class RegisterPostulanteDto
    {
        public int idPostulante { get; set; }

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [StringLength(8, MinimumLength = 8,
            ErrorMessage = "El DNI debe tener exactamente 8 dígitos")]
        [RegularExpression(@"^[0-9]{8}$",
            ErrorMessage = "El DNI debe contener exactamente 8 dígitos")]
        public string? dni { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres")]
        public string? nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede superar los 100 caracteres")]
        [MinLength(2, ErrorMessage = "El apellido debe tener al menos 2 caracteres")]
        public string? apellido { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [StringLength(150, ErrorMessage = "El email no puede superar los 150 caracteres")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido")]
        public string? email { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(20, ErrorMessage = "El teléfono no puede superar los 20 caracteres")]
        [RegularExpression(@"^[0-9]+$",
            ErrorMessage = "El teléfono debe contener solamente números")]
        public string? telefono { get; set; }

        [Required(ErrorMessage = "La profesión es obligatoria")]
        [StringLength(100, ErrorMessage = "La profesión no puede superar los 100 caracteres")]
        [MinLength(2, ErrorMessage = "La profesión debe tener al menos 2 caracteres")]
        public string? profesion { get; set; }

        [Required(ErrorMessage = "La experiencia es obligatoria")]
        public string? experiencia { get; set; }

        public string? rutaCv { get; set; }
    }
}