using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class TiposAusencium
{
    public int IdTipoAusencia { get; set; }

    public string Nombre { get; set; } = null!;

    public bool? RequiereJustificacion { get; set; }

    public int? DiasMaximo { get; set; }

    public bool? Remunerado { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Ausencia> Ausencia { get; set; } = new List<Ausencia>();
}
