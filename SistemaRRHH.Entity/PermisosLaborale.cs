using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class PermisosLaborale
{
    public int IdPermisoLaboral { get; set; }

    public int IdEmpleado { get; set; }

    public string TipoPermiso { get; set; } = null!;

    public DateOnly FechaPermiso { get; set; }

    public TimeOnly? HoraInicio { get; set; }

    public TimeOnly? HoraFin { get; set; }

    public decimal? HorasSolicitadas { get; set; }

    public string Motivo { get; set; } = null!;

    public bool? ConGoceHaber { get; set; }

    public string? DocumentoAdjunto { get; set; }

    public string? Estado { get; set; }

    public int? AprobadoPor { get; set; }

    public DateTime? FechaAprobacion { get; set; }

    public string? Comentarios { get; set; }

    public DateTime? FechaSolicitud { get; set; }

    public virtual Usuario? AprobadoPorNavigation { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
