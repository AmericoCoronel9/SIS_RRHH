using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Competencia
{
    public int IdCompetencia { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Tipo { get; set; } = null!;

    public decimal? PesoPorcentual { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<DetalleEvaluacionCompetencia> DetalleEvaluacionCompetencia { get; set; } = new List<DetalleEvaluacionCompetencia>();
}
