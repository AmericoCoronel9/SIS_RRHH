using System;
using System.Collections.Generic;

namespace SistemaRRHH.Entity;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public string CodigoEmpleado { get; set; } = null!;

    public string Dni { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string ApellidoMaterno { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public string Genero { get; set; } = null!;

    public string EstadoCivil { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Distrito { get; set; }

    public string? Provincia { get; set; }

    public string? DepartamentoUbicacion { get; set; }

    public string? Telefono { get; set; }

    public string? Celular { get; set; }

    public string? EmailPersonal { get; set; }

    public string? EmailCorporativo { get; set; }

    public int? IdDepartamento { get; set; }

    public int? IdCargo { get; set; }

    public DateOnly FechaIngreso { get; set; }

    public string TipoContrato { get; set; } = null!;

    public string RegimenLaboral { get; set; } = null!;

    public string? EstadoLaboral { get; set; }

    public string? Banco { get; set; }

    public string? NumeroCuenta { get; set; }

    public string? TipoCuenta { get; set; }

    public string? Cci { get; set; }

    public int? IdUsuario { get; set; }

    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual ICollection<Ausencia> Ausencia { get; set; } = new List<Ausencia>();

    public virtual ICollection<BeneficiosEmpleado> BeneficiosEmpleados { get; set; } = new List<BeneficiosEmpleado>();

    public virtual ICollection<ComunicadosEmpleado> ComunicadosEmpleados { get; set; } = new List<ComunicadosEmpleado>();

    public virtual ICollection<ContactosEmergencium> ContactosEmergencia { get; set; } = new List<ContactosEmergencium>();

    public virtual ICollection<Departamento> Departamentos { get; set; } = new List<Departamento>();

    public virtual ICollection<EmpleadosHorario> EmpleadosHorarios { get; set; } = new List<EmpleadosHorario>();

    public virtual ICollection<EvaluacionesDesempeno> EvaluacionesDesempenoIdEmpleadoNavigations { get; set; } = new List<EvaluacionesDesempeno>();

    public virtual ICollection<EvaluacionesDesempeno> EvaluacionesDesempenoIdEvaluadorNavigations { get; set; } = new List<EvaluacionesDesempeno>();

    public virtual ICollection<HistorialLaboral> HistorialLaborals { get; set; } = new List<HistorialLaboral>();

    public virtual Cargo? IdCargoNavigation { get; set; }

    public virtual Departamento? IdDepartamentoNavigation { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual ICollection<InscripcionesCapacitacion> InscripcionesCapacitacions { get; set; } = new List<InscripcionesCapacitacion>();

    public virtual ICollection<Nomina> Nominas { get; set; } = new List<Nomina>();

    public virtual ICollection<Objetivo> Objetivos { get; set; } = new List<Objetivo>();

    public virtual ICollection<PermisosLaborale> PermisosLaborales { get; set; } = new List<PermisosLaborale>();

    public virtual ICollection<SegurosEmpleado> SegurosEmpleados { get; set; } = new List<SegurosEmpleado>();

    public virtual ICollection<SolicitudesVacacione> SolicitudesVacaciones { get; set; } = new List<SolicitudesVacacione>();

    public virtual ICollection<Vacacione> Vacaciones { get; set; } = new List<Vacacione>();
}
