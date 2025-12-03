using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRRHH.BLL.Interfaces
{
    public interface IDepartamentoService
    {
            Task<List<Departamento>> ObtenerTodos();
            Task<Departamento> ObtenerPorId(int id);
            Task<bool> Crear(Departamento departamento);
            Task<bool> Editar(Departamento departamento);
            Task<bool> Eliminar(int id);

            // Para llenar el Dropdown de "Asignar Jefe"
            Task<List<Empleado>> ObtenerEmpleadosParaJefe();
        
    }
}
