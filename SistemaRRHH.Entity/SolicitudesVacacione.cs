using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class SolicitudesVacacione
{
    public int IdSolicitud { get; set; }

    public int IdEmpleado { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int DiasSolicitados { get; set; }

    public string? Motivo { get; set; }

    public string? Estado { get; set; }

    public int? AprobadoPor { get; set; }

    public DateTime? FechaAprobacion { get; set; }

    public string? Comentarios { get; set; }

    public DateTime? FechaSolicitud { get; set; }

    public virtual Usuario? AprobadoPorNavigation { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
