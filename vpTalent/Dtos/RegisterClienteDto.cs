using System.ComponentModel.DataAnnotations;

namespace vpTalent.Dtos
{
    public class RegisterClienteDto
    {
        public int idCliente { get; set; }

        public string? codigo { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria")]
        [StringLength(150, ErrorMessage = "La razón social no puede superar los 150 caracteres")]
        public string? razonSocial { get; set; }

        [Required(ErrorMessage = "El RUC es obligatorio")]
        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "El RUC debe tener exactamente 11 dígitos")]
        [RegularExpression(@"^[0-9]+$",
            ErrorMessage = "El RUC debe contener solamente números")]
        public string? ruc { get; set; }

        [Required(ErrorMessage = "El contacto es obligatorio")]
        [StringLength(100, ErrorMessage = "El contacto no puede superar los 100 caracteres")]
        public string? contacto { get; set; }

        [Required(ErrorMessage = "El cargo del contacto es obligatorio")]
        [StringLength(80, ErrorMessage = "El cargo del contacto no puede superar los 80 caracteres")]
        public string? cargoContacto { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [StringLength(150, ErrorMessage = "El email no puede superar los 150 caracteres")]
        [EmailAddress(ErrorMessage = "Ingrese un email válido")]
        public string? email { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(9, MinimumLength = 9,
            ErrorMessage = "El teléfono debe tener exactamente 9 dígitos")]
        [RegularExpression(@"^[0-9]+$",
            ErrorMessage = "El teléfono debe contener solamente números")]
        public string? telefono { get; set; }
    }
}