using SistemaRRHH.Entity;

namespace SistemaRrhhWeb.Models
{
    public class VMEmpleadoIndex
    {
        public List<Empleado> ListaEmpleados { get; set; } = new List<Empleado>();

        // Objeto para capturar datos del formulario (Nuevo Empleado)
        public Empleado NuevoEmpleado { get; set; } = new Empleado();

        // Listas auxiliares para llenar los Dropdowns (Combos)
        public List<Cargo> ListaCargos { get; set; } = new List<Cargo>();
        public List<Departamento> ListaDepartamentos { get; set; } = new List<Departamento>();
    }
}
