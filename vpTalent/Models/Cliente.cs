using System;
using System.Collections.Generic;

namespace vpTalent.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string Codigo { get; set; } = null!;

    public string RazonSocial { get; set; } = null!;

    public string Ruc { get; set; } = null!;

    public string Contacto { get; set; } = null!;

    public string CargoContacto { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public DateOnly FechaRegistro { get; set; }

    public virtual ICollection<Vacante> Vacantes { get; set; } = new List<Vacante>();
}
