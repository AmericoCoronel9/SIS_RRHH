using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRRHH.BLL.Interfaces
{
    public interface ICargoService
    {
        Task<List<Cargo>> ObtenerTodos();
        Task<Cargo> ObtenerPorId(int id);
        Task<bool> Crear(Cargo cargo);
        Task<bool> Editar(Cargo cargo);
        Task<bool> Eliminar(int id);
    }
}
