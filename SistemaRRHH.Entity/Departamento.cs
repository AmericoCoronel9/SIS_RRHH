using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Departamento
{
    public int IdDepartamento { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdJefe { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<Comunicado> Comunicados { get; set; } = new List<Comunicado>();

    public virtual ICollection<Convocatoria> Convocatoria { get; set; } = new List<Convocatoria>();

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public virtual ICollection<HistorialLaboral> HistorialLaborals { get; set; } = new List<HistorialLaboral>();

    public virtual Empleado? IdJefeNavigation { get; set; }
}
