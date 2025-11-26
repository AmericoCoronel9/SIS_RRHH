using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class CategoriasCapacitacion
{
    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Capacitacione> Capacitaciones { get; set; } = new List<Capacitacione>();
}
 