using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Convocatoria
{
    public int IdConvocatoria { get; set; }

    public string Titulo { get; set; } = null!;

    public int IdCargo { get; set; }

    public int IdDepartamento { get; set; }

    public int Vacantes { get; set; }

    public string DescripcionPuesto { get; set; } = null!;

    public string Requisitos { get; set; } = null!;

    public decimal? SalarioMinimo { get; set; }

    public decimal? SalarioMaximo { get; set; }

    public string? TipoContrato { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaCierre { get; set; }

    public string? Estado { get; set; }

    public int? Responsable { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual Cargo IdCargoNavigation { get; set; } = null!;

    public virtual Departamento IdDepartamentoNavigation { get; set; } = null!;

    public virtual ICollection<Postulacione> Postulaciones { get; set; } = new List<Postulacione>();

    public virtual Usuario? ResponsableNavigation { get; set; }
}
