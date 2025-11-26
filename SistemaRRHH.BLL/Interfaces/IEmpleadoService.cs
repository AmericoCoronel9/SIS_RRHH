using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRRHH.BLL.Interfaces
{
    public interface IEmpleadoService
    {
        Task<List<Empleado>> ObtenerTodos();
        Task<List<Empleado>> BuscarPorNombre(string nombre);
        Task<Empleado> ObtenerPorId(int id);
        Task<bool> Crear(Empleado empleado);
        Task<bool> Editar(Empleado empleado);
        Task<bool> Eliminar(int id);

        // Métodos auxiliares para los Dropdowns
        Task<List<Cargo>> ObtenerListaCargos();
        Task<List<Departamento>> ObtenerListaDepartamentos();
    }
}
