using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class ComunicadosEmpleado
{
    public int IdComunicado { get; set; }

    public int IdEmpleado { get; set; }

    public bool? Leido { get; set; }

    public DateTime? FechaLectura { get; set; }

    public virtual Comunicado IdComunicadoNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
