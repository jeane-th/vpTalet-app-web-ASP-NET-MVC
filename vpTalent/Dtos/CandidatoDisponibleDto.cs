namespace vpTalent.Dtos
{
    public class CandidatoDisponibleDto
    {
        public int IdPostulante { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Profesion { get; set; } = string.Empty;
    }
}