using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class DetalleNomina
{
    public int IdDetalle { get; set; }

    public int IdNomina { get; set; }

    public int IdConcepto { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal Monto { get; set; }

    public string? Observaciones { get; set; }

    public virtual ConceptosNomina IdConceptoNavigation { get; set; } = null!;

    public virtual Nomina IdNominaNavigation { get; set; } = null!;
}
