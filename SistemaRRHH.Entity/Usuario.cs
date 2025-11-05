using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Username { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public int IdRol { get; set; }

    public DateTime? UltimoAcceso { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual ICollection<Ausencia> Ausencia { get; set; } = new List<Ausencia>();

    public virtual ICollection<Comunicado> Comunicados { get; set; } = new List<Comunicado>();

    public virtual ICollection<Convocatoria> Convocatoria { get; set; } = new List<Convocatoria>();

    public virtual Empleado? Empleado { get; set; }

    public virtual ICollection<Entrevista> Entrevista { get; set; } = new List<Entrevista>();

    public virtual Role IdRolNavigation { get; set; } = null!;

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual ICollection<PermisosLaborale> PermisosLaborales { get; set; } = new List<PermisosLaborale>();

    public virtual ICollection<Sancione> Sanciones { get; set; } = new List<Sancione>();

    public virtual ICollection<SolicitudesVacacione> SolicitudesVacaciones { get; set; } = new List<SolicitudesVacacione>();
}
