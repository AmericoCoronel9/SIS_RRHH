using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Postulacione
{
    public int IdPostulacion { get; set; }

    public int IdConvocatoria { get; set; }

    public int IdPostulante { get; set; }

    public DateTime? FechaPostulacion { get; set; }

    public string? Estado { get; set; }

    public decimal? Puntaje { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<Entrevista> Entrevista { get; set; } = new List<Entrevista>();

    public virtual Convocatoria IdConvocatoriaNavigation { get; set; } = null!;

    public virtual Postulante IdPostulanteNavigation { get; set; } = null!;
}
