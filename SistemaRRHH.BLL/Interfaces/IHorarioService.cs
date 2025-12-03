using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRRHH.BLL.Interfaces
{
    public interface IHorarioService
    {
        Task<List<Horario>> ObtenerTodos();
        Task<Horario> ObtenerPorId(int id);
        Task<bool> Crear(Horario horario);
        Task<bool> Editar(Horario horario);
        Task<bool> Eliminar(int id);
    }
}
