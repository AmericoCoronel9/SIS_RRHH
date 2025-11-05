using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class BeneficiosEmpleado
{
    public int IdBeneficioEmpleado { get; set; }

    public int IdEmpleado { get; set; }

    public int IdTipoBeneficio { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public decimal MontoAsignado { get; set; }

    public string? Estado { get; set; }

    public string? Observaciones { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual TiposBeneficio IdTipoBeneficioNavigation { get; set; } = null!;
}
