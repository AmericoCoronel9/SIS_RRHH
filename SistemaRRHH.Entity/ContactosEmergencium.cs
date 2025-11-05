using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class ContactosEmergencium
{
    public int IdContacto { get; set; }

    public int IdEmpleado { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string Parentesco { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string? Direccion { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
