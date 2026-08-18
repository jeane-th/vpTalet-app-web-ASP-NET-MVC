using System;
using System.Collections.Generic;

namespace vpTalent.Models;

public partial class Entrevistum
{
    public int IdEntrevista { get; set; }

    public int IdParticipacion { get; set; }

    public int? IdUsuarioRealiza { get; set; }

    public DateOnly FechaEntrevista { get; set; }

    public TimeOnly HoraEntrevista { get; set; }

    public string Modalidad { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public string Resultado { get; set; } = null!;

    public string? Observacion { get; set; }

    public string? ComentarioResultado { get; set; }

    public virtual ParticipacionProceso IdParticipacionNavigation { get; set; } = null!;

    public virtual Usuario? IdUsuarioRealizaNavigation { get; set; }
}
