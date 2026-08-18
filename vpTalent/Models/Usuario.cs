using System;
using System.Collections.Generic;

namespace vpTalent.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateOnly FechaRegistro { get; set; }

    public virtual ICollection<Entrevistum> Entrevista { get; set; } = new List<Entrevistum>();

    public virtual ICollection<Proceso> Procesos { get; set; } = new List<Proceso>();
}
