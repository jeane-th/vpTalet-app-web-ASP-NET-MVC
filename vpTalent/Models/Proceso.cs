using System;
using System.Collections.Generic;

namespace vpTalent.Models;

public partial class Proceso
{
    public int IdProceso { get; set; }

    public string Codigo { get; set; } = null!;

    public int IdVacante { get; set; }

    public int IdUsuario { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaLimite { get; set; }

    public DateOnly? FechaCierre { get; set; }

    public string Estado { get; set; } = null!;

    public string? MotivoCierre { get; set; }

    public int CantidadCandidatosTerna { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual Vacante IdVacanteNavigation { get; set; } = null!;

    public virtual ICollection<ParticipacionProceso> ParticipacionProcesos { get; set; } = new List<ParticipacionProceso>();
}
