using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class SeguimientoObjetivo
{
    public int IdSeguimiento { get; set; }

    public int IdObjetivo { get; set; }

    public DateOnly FechaSeguimiento { get; set; }

    public decimal AvancePorcentual { get; set; }

    public string? Logros { get; set; }

    public string? Dificultades { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual Objetivo IdObjetivoNavigation { get; set; } = null!;
}
