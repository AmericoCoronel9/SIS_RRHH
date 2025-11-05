using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class PeriodosNomina
{
    public int IdPeriodo { get; set; }

    public int Anio { get; set; }

    public int Mes { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public DateOnly FechaPago { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<Nomina> Nominas { get; set; } = new List<Nomina>();
}
