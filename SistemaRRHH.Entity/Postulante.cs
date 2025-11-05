using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Postulante
{
    public int IdPostulante { get; set; }

    public string Dni { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string ApellidoMaterno { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public string Genero { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Celular { get; set; }

    public string? Direccion { get; set; }

    public string? CvUrl { get; set; }

    public string? LinkedinUrl { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual ICollection<Postulacione> Postulaciones { get; set; } = new List<Postulacione>();
}
