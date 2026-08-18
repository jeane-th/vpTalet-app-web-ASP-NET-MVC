using System.ComponentModel.DataAnnotations;
using vpTalent.Enums;

namespace vpTalent.Dtos
{
    public class RegisterUsuarioDto
    {
        public int idUsuario { get; set; }

        public string? codigo { get; set; }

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

        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string? password { get; set; }


        [Required(ErrorMessage = "El rol es obligatorio")]
        [EnumDataType(
            typeof(RolUsuario),
            ErrorMessage = "Seleccione un rol válido"
        )]
        public RolUsuario? rol { get; set; }
    }
}