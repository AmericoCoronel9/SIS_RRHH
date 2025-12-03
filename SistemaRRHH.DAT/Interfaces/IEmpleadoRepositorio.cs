using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using SistemaRRHH.Entity;

namespace SistemaRRHH.DAT.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<bool> Insertar(T modelo);
        Task<bool> Actualizar(T modelo);
        Task<bool> Eliminar(int id);
        Task<T> Obtener(int id);
        Task<IQueryable<T>> ObtenerTodos();
        Task<IQueryable<T>> Consultar(Expression<Func<T, bool>> filtro = null);
    }

}
