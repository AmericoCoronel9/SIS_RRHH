using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class DetalleEvaluacionCompetencia
{
    public int IdDetalle { get; set; }

    public int IdEvaluacion { get; set; }

    public int IdCompetencia { get; set; }

    public decimal Puntaje { get; set; }

    public string? Comentario { get; set; }

    public virtual Competencia IdCompetenciaNavigation { get; set; } = null!;

    public virtual EvaluacionesDesempeno IdEvaluacionNavigation { get; set; } = null!;
}
