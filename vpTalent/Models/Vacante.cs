using System;
using System.Collections.Generic;

namespace vpTalent.Models;

public partial class Vacante
{
    public int IdVacante { get; set; }

    public string Codigo { get; set; } = null!;

    public string Cargo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string? Perfil { get; set; }

    public int CantidadVacantes { get; set; }

    public int CantidadCubiertas { get; set; }

    public string Modalidad { get; set; } = null!;

    public string Ubicacion { get; set; } = null!;

    public decimal SalarioMinimo { get; set; }

    public decimal SalarioMaximo { get; set; }

    public string Estado { get; set; } = null!;

    public DateOnly FechaSolicitud { get; set; }

    public DateOnly FechaLimite { get; set; }

    public int IdCliente { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Proceso? Proceso { get; set; }
}
