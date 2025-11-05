using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class PeriodosEvaluacion
{
    public int IdPeriodoEvaluacion { get; set; }

    public string Nombre { get; set; } = null!;

    public int Anio { get; set; }

    public string Periodo { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public DateOnly FechaLimiteEvaluacion { get; set; }

    public string? Estado { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<EvaluacionesDesempeno> EvaluacionesDesempenos { get; set; } = new List<EvaluacionesDesempeno>();

    public virtual ICollection<Objetivo> Objetivos { get; set; } = new List<Objetivo>();
}
