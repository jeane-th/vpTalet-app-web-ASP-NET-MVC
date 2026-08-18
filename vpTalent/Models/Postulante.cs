using System;
using System.Collections.Generic;

namespace vpTalent.Models;

public partial class Postulante
{
    public int IdPostulante { get; set; }

    public string Codigo { get; set; } = null!;

    public string Dni { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Profesion { get; set; } = null!;

    public string Experiencia { get; set; } = null!;

    public string RutaCv { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateOnly FechaRegistro { get; set; }

    public virtual ICollection<ParticipacionProceso> ParticipacionProcesos { get; set; } = new List<ParticipacionProceso>();
}
