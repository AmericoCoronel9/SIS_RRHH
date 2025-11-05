using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Horario
{
    public int IdHorario { get; set; }

    public string Nombre { get; set; } = null!;

    public TimeOnly HoraEntrada { get; set; }

    public TimeOnly HoraSalida { get; set; }

    public int? MinutosTolerancia { get; set; }

    public decimal HorasTrabajo { get; set; }

    public string DiasLaborales { get; set; } = null!;

    public string? Estado { get; set; }

    public virtual ICollection<EmpleadosHorario> EmpleadosHorarios { get; set; } = new List<EmpleadosHorario>();
}
