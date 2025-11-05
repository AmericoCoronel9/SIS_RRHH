using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Objetivo
{
    public int IdObjetivo { get; set; }

    public int IdEmpleado { get; set; }

    public int IdPeriodoEvaluacion { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Indicador { get; set; }

    public string? Meta { get; set; }

    public decimal PesoPorcentual { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual PeriodosEvaluacion IdPeriodoEvaluacionNavigation { get; set; } = null!;

    public virtual ICollection<SeguimientoObjetivo> SeguimientoObjetivos { get; set; } = new List<SeguimientoObjetivo>();
}
