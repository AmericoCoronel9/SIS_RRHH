using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class CategoriasComunicacion
{
    public int IdCategoriaComunicacion { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Icono { get; set; }

    public string? Color { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Comunicado> Comunicados { get; set; } = new List<Comunicado>();
}
