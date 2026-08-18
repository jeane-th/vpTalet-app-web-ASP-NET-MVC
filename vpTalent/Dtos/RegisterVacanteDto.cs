using System.ComponentModel.DataAnnotations;
using vpTalent.Enums;

namespace vpTalent.Dtos
{
    public class RegisterVacanteDto
    {
        [Required(ErrorMessage = "El cargo es obligatorio")]
        [StringLength(100, ErrorMessage = "El cargo no puede superar los 100 caracteres")]
        [MinLength(3, ErrorMessage = "El cargo debe tener al menos 3 caracteres")]
        public string? cargo { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(4000, ErrorMessage = "La descripción no puede superar los 4000 caracteres")]
        [MinLength(20, ErrorMessage = "La descripción debe tener al menos 20 caracteres")]
        public string? descripcion { get; set; }

        [StringLength(4000, ErrorMessage = "El perfil no puede superar los 4000 caracteres")]
        public string? perfil { get; set; }

        [Required(ErrorMessage = "La cantidad de vacantes es obligatoria")]
        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad de vacantes debe ser mayor que cero")]
        public int? cantidadVacantes { get; set; }

        [Required(ErrorMessage = "La modalidad es obligatoria")]
        [EnumDataType(typeof(ModalidadVacante),
            ErrorMessage = "Seleccione una modalidad válida")]
        public ModalidadVacante? modalidad { get; set; }

        [Required(ErrorMessage = "La ubicación es obligatoria")]
        [StringLength(150, ErrorMessage = "La ubicación no puede superar los 150 caracteres")]
        [MinLength(3, ErrorMessage = "La ubicación debe tener al menos 3 caracteres")]
        public string? ubicacion { get; set; }

        [Required(ErrorMessage = "El salario mínimo es obligatorio")]
        [Range(0.01, double.MaxValue,
            ErrorMessage = "El salario mínimo debe ser mayor que cero")]
        public decimal? salarioMinimo { get; set; }

        [Required(ErrorMessage = "El salario máximo es obligatorio")]
        [Range(0.01, double.MaxValue,
            ErrorMessage = "El salario máximo debe ser mayor que cero")]
        public decimal? salarioMaximo { get; set; }

        [Required(ErrorMessage = "La fecha límite es obligatoria")]
        public DateOnly? fechaLimite { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar un cliente válido")]
        public int? idCliente { get; set; }
    }
}