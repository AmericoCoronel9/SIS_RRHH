using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Asistencia
{
    public int IdAsistencia { get; set; }

    public int IdEmpleado { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly? HoraEntrada { get; set; }

    public TimeOnly? HoraSalida { get; set; }

    public int? MinutosTardanza { get; set; }

    public decimal? HorasTrabajadas { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
