using SistemaRRHH.Entity;

namespace SistemaRrhhWeb.Models
{
    public class VMDepartamentoIndex
    {
        public List<Departamento> ListaDepartamentos { get; set; } = new List<Departamento>();
        public Departamento NuevoDepartamento { get; set; } = new Departamento();

        // Lista para seleccionar al jefe
        public List<Empleado> ListaEmpleados { get; set; } = new List<Empleado>();
    }
}
