namespace vpTalent.Dtos
{
    public class EntrevistaDetalleDto
    {
        public int IdEntrevista { get; set; }

        public string NombrePostulante { get; set; } = null!;

        public DateOnly FechaEntrevista { get; set; }

        public TimeOnly HoraEntrevista { get; set; }

        public string Modalidad { get; set; } = null!;

        public string? Observacion { get; set; }

        public string Estado { get; set; } = null!;

        public string Resultado { get; set; } = null!;

        public string? UsuarioRealiza { get; set; }

        public string? ComentarioResultado { get; set; }
    }
}