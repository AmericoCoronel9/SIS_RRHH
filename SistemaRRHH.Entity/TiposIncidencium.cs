using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class TiposIncidencium
{
    public int IdTipoIncidencia { get; set; }

    public string Nombre { get; set; } = null!;

    public string Gravedad { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? SancionSugerida { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();
}
