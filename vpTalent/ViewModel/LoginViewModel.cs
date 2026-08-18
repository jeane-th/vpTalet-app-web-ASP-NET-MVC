using System.ComponentModel.DataAnnotations;

namespace vpTalent.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese su correo")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Ingrese su contraseña")]
        public string Password { get; set; } = "";
    }
}