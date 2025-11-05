using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Cargo
{
    public int IdCargo { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? NivelJerarquico { get; set; }

    public decimal? SalarioBase { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<Convocatoria> Convocatoria { get; set; } = new List<Convocatoria>();

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public virtual ICollection<HistorialLaboral> HistorialLaborals { get; set; } = new List<HistorialLaboral>();
}
