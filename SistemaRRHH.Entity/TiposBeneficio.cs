using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class TiposBeneficio
{
    public int IdTipoBeneficio { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal? Monto { get; set; }

    public string Frecuencia { get; set; } = null!;

    public bool? AfectoImpuesto { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<BeneficiosEmpleado> BeneficiosEmpleados { get; set; } = new List<BeneficiosEmpleado>();
}
