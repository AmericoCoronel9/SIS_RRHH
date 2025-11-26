using SistemaRRHH.DAT.DBContext;
using SistemaRRHH.DAT.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SistemaRRHH.DAT.Implementacion
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly SisRrhhPónponpuriContext _dbContext;

        public GenericRepository(SisRrhhPónponpuriContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Insertar(T modelo)
        {
            try
            {
                _dbContext.Set<T>().Add(modelo);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> Actualizar(T modelo)
        {
            try
            {
                _dbContext.Set<T>().Update(modelo);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> Eliminar(int id)
        {
            try
            {
                var modelo = await _dbContext.Set<T>().FindAsync(id);
                if (modelo == null) return false;
                _dbContext.Set<T>().Remove(modelo);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<T> Obtener(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public async Task<IQueryable<T>> ObtenerTodos()
        {
            // Retornamos IQueryable para poder hacer Includes después si es necesario
            return _dbContext.Set<T>().AsQueryable();
        }

        public async Task<IQueryable<T>> Consultar(Expression<Func<T, bool>> filtro = null)
        {
            IQueryable<T> query = _dbContext.Set<T>();
            if (filtro != null) query = query.Where(filtro);
            return query;
        }
    }
}
