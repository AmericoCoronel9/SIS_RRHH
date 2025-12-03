using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SistemaRRHH.BLL.Interfaces
{
    public interface IHistorialService
    {
        Task<List<HistorialLaboral>> ObtenerTodos();
        Task<List<HistorialLaboral>> ObtenerPorEmpleado(int idEmpleado);
        Task<HistorialLaboral> ObtenerPorId(int id);
        Task<bool> Crear(HistorialLaboral historial);
        Task<bool> Editar(HistorialLaboral historial);
        Task<bool> Eliminar(int id);

        // Listas para los combos
        Task<List<Empleado>> ObtenerEmpleados();
        Task<List<Cargo>> ObtenerCargos();
        Task<List<Departamento>> ObtenerDepartamentos();
    }
}
