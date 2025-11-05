using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Vacacione
{
    public int IdVacacion { get; set; }

    public int IdEmpleado { get; set; }

    public int AnioPeriodo { get; set; }

    public int DiasGenerados { get; set; }

    public int? DiasTomados { get; set; }

    public int DiasDisponibles { get; set; }

    public int? DiasVendidos { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
