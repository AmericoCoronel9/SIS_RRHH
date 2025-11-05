using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class HistorialLaboral
{
    public int IdHistorial { get; set; }

    public int IdEmpleado { get; set; }

    public int IdCargo { get; set; }

    public int IdDepartamento { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string? MotivoCambio { get; set; }

    public string? Observaciones { get; set; }

    public virtual Cargo IdCargoNavigation { get; set; } = null!;

    public virtual Departamento IdDepartamentoNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
