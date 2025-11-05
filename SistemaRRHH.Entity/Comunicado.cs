using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Comunicado
{
    public int IdComunicado { get; set; }

    public string Titulo { get; set; } = null!;

    public string Contenido { get; set; } = null!;

    public int? IdCategoriaComunicacion { get; set; }

    public string? Prioridad { get; set; }

    public string Tipo { get; set; } = null!;

    public DateOnly FechaPublicacion { get; set; }

    public DateOnly? FechaVigenciaInicio { get; set; }

    public DateOnly? FechaVigenciaFin { get; set; }

    public string? AdjuntoUrl { get; set; }

    public int PublicadoPor { get; set; }

    public string? Destinatarios { get; set; }

    public int? IdDepartamento { get; set; }

    public bool? Visible { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<ComunicadosEmpleado> ComunicadosEmpleados { get; set; } = new List<ComunicadosEmpleado>();

    public virtual CategoriasComunicacion? IdCategoriaComunicacionNavigation { get; set; }

    public virtual Departamento? IdDepartamentoNavigation { get; set; }

    public virtual Usuario PublicadoPorNavigation { get; set; } = null!;
}
