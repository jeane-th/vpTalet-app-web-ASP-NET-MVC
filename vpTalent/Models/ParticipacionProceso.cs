using System;
using System.Collections.Generic;

namespace vpTalent.Models;

public partial class ParticipacionProceso
{
    public int IdParticipacion { get; set; }

    public int IdProceso { get; set; }

    public int IdPostulante { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observacion { get; set; }

    public DateOnly FechaRegistro { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public virtual ICollection<Entrevistum> Entrevista { get; set; } = new List<Entrevistum>();

    public virtual Postulante IdPostulanteNavigation { get; set; } = null!;

    public virtual Proceso IdProcesoNavigation { get; set; } = null!;
}
