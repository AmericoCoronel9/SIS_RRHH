using SistemaRRHH.DAT.DBContext;
using SistemaRRHH.DAT.Interfaces;
using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace SistemaRRHH.DAT.Implementacion
{
    public class HistorialRepository : GenericRepository<HistorialLaboral>, IHistorialRepository
    {
        private readonly SisRrhhPónponpuriContext _dbContext;

        public HistorialRepository(SisRrhhPónponpuriContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public new async Task<IQueryable<HistorialLaboral>> ObtenerTodos()
        {
            return  _dbContext.HistorialLaborals
                .Include(h => h.IdEmpleadoNavigation)
                .Include(h => h.IdCargoNavigation)
                .Include(h => h.IdDepartamentoNavigation)
                .AsQueryable();
        }
    }
}
