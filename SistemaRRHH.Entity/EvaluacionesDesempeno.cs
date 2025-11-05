using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class EvaluacionesDesempeno
{
    public int IdEvaluacion { get; set; }

    public int IdEmpleado { get; set; }

    public int IdPeriodoEvaluacion { get; set; }

    public int IdEvaluador { get; set; }

    public string TipoEvaluacion { get; set; } = null!;

    public decimal? PuntajeTotal { get; set; }

    public string? Calificacion { get; set; }

    public string? Fortalezas { get; set; }

    public string? AreasMejora { get; set; }

    public string? PlanDesarrollo { get; set; }

    public string? Comentarios { get; set; }

    public string? Estado { get; set; }

    public DateOnly? FechaEvaluacion { get; set; }

    public DateOnly? FechaAprobacion { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<DetalleEvaluacionCompetencia> DetalleEvaluacionCompetencia { get; set; } = new List<DetalleEvaluacionCompetencia>();

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual Empleado IdEvaluadorNavigation { get; set; } = null!;

    public virtual PeriodosEvaluacion IdPeriodoEvaluacionNavigation { get; set; } = null!;
}
