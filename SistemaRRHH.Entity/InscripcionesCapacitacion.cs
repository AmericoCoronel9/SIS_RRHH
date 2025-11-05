using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class InscripcionesCapacitacion
{
    public int IdInscripcion { get; set; }

    public int IdCapacitacion { get; set; }

    public int IdEmpleado { get; set; }

    public DateTime? FechaInscripcion { get; set; }

    public string? EstadoInscripcion { get; set; }

    public bool? Aprobado { get; set; }

    public decimal? Nota { get; set; }

    public int? HorasAsistidas { get; set; }

    public bool? CertificadoEmitido { get; set; }

    public DateOnly? FechaCertificado { get; set; }

    public string? Comentarios { get; set; }

    public virtual Capacitacione IdCapacitacionNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
