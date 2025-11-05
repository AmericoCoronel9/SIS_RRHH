using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Incidencia
{
    public int IdIncidencia { get; set; }

    public int IdEmpleado { get; set; }

    public int IdTipoIncidencia { get; set; }

    public DateOnly FechaIncidencia { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Testigos { get; set; }

    public string? Evidencias { get; set; }

    public int ReportadoPor { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual TiposIncidencium IdTipoIncidenciaNavigation { get; set; } = null!;

    public virtual Usuario ReportadoPorNavigation { get; set; } = null!;

    public virtual ICollection<Sancione> Sanciones { get; set; } = new List<Sancione>();
}
