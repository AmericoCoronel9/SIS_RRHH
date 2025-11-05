using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Sancione
{
    public int IdSancion { get; set; }

    public int IdIncidencia { get; set; }

    public string TipoSancion { get; set; } = null!;

    public int? DiasSuspension { get; set; }

    public decimal? MontoMulta { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool? Notificado { get; set; }

    public DateOnly? FechaNotificacion { get; set; }

    public string? ArchivoDocumento { get; set; }

    public string? Estado { get; set; }

    public int? AprobadoPor { get; set; }

    public DateOnly? FechaAprobacion { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual Usuario? AprobadoPorNavigation { get; set; }

    public virtual Incidencia IdIncidenciaNavigation { get; set; } = null!;
}
