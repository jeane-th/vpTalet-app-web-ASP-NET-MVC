using vpTalent.Dtos;

namespace vpTalent.ViewModel
{
    public class EditVacanteViewModel : RegisterVacanteDto
    {
        public string? razonSocialCliente { get; set; }

        public string? rucCliente { get; set; }
    }
}