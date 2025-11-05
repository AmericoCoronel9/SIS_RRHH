using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class TiposSeguro
{
    public int IdTipoSeguro { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Proveedor { get; set; }

    public string? Descripcion { get; set; }

    public decimal? CostoMensual { get; set; }

    public decimal? PorcentajeEmpleador { get; set; }

    public decimal? PorcentajeEmpleado { get; set; }

    public bool? Obligatorio { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<SegurosEmpleado> SegurosEmpleados { get; set; } = new List<SegurosEmpleado>();
}
