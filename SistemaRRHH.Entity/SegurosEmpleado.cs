using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class SegurosEmpleado
{
    public int IdSeguroEmpleado { get; set; }

    public int IdEmpleado { get; set; }

    public int IdTipoSeguro { get; set; }

    public string? NumeroPoliza { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string? Beneficiarios { get; set; }

    public string? Estado { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual TiposSeguro IdTipoSeguroNavigation { get; set; } = null!;
}
