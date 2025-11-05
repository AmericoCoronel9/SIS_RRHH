using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class EmpleadosHorario
{
    public int IdEmpleado { get; set; }

    public int IdHorario { get; set; }

    public DateOnly FechaAsignacion { get; set; }

    public DateOnly? FechaFin { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual Horario IdHorarioNavigation { get; set; } = null!;
}
