using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Capacitacione
{
    public int IdCapacitacion { get; set; }

    public string Titulo { get; set; } = null!;

    public int IdCategoria { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Objetivos { get; set; }

    public string Modalidad { get; set; } = null!;

    public string? Instructor { get; set; }

    public string? Proveedor { get; set; }

    public int DuracionHoras { get; set; }

    public decimal? Costo { get; set; }

    public int? CuposMaximos { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public string? Horario { get; set; }

    public string? Lugar { get; set; }

    public string? LinkVirtual { get; set; }

    public bool? Certificado { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual CategoriasCapacitacion IdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<InscripcionesCapacitacion> InscripcionesCapacitacions { get; set; } = new List<InscripcionesCapacitacion>();
}
