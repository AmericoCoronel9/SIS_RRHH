using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Nomina
{
    public int IdNomina { get; set; }

    public int IdEmpleado { get; set; }

    public int IdPeriodo { get; set; }

    public decimal SueldoBase { get; set; }

    public decimal? TotalIngresos { get; set; }

    public decimal? TotalDescuentos { get; set; }

    public decimal? TotalAportaciones { get; set; }

    public decimal SueldoNeto { get; set; }

    public decimal? Essalud { get; set; }

    public decimal? Onp { get; set; }

    public decimal? Afp { get; set; }

    public decimal? ComisionAfp { get; set; }

    public decimal? SeguroAfp { get; set; }

    public decimal? RetencionQuinta { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCalculo { get; set; }

    public DateTime? FechaAprobacion { get; set; }

    public DateTime? FechaPago { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<DetalleNomina> DetalleNominas { get; set; } = new List<DetalleNomina>();

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual PeriodosNomina IdPeriodoNavigation { get; set; } = null!;
}
