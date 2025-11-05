using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class ConceptosNomina
{
    public int IdConcepto { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public bool? EsFijo { get; set; }

    public string BaseCalculo { get; set; } = null!;

    public decimal? Valor { get; set; }

    public string? Formula { get; set; }

    public bool? AfectoQuintaCategoria { get; set; }

    public bool? AfectoEssalud { get; set; }

    public string? Estado { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<DetalleNomina> DetalleNominas { get; set; } = new List<DetalleNomina>();
}
