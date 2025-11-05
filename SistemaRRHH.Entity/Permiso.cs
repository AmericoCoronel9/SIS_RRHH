using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Permiso
{
    public int IdPermiso { get; set; }

    public string Nombre { get; set; } = null!;

    public string Modulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Role> IdRols { get; set; } = new List<Role>();
}
