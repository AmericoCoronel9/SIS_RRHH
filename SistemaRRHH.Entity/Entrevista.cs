using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Entrevista
{
    public int IdEntrevista { get; set; }

    public int IdPostulacion { get; set; }

    public string TipoEntrevista { get; set; } = null!;

    public DateTime FechaEntrevista { get; set; }

    public int? IdEntrevistador { get; set; }

    public int? DuracionMinutos { get; set; }

    public string? Lugar { get; set; }

    public string? LinkVirtual { get; set; }

    public string? Resultado { get; set; }

    public decimal? Puntaje { get; set; }

    public string? Comentarios { get; set; }

    public virtual Usuario? IdEntrevistadorNavigation { get; set; }

    public virtual Postulacione IdPostulacionNavigation { get; set; } = null!;
}
