using SistemaRRHH.DAT.DBContext;
using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaRRHH.DAT.Interfaces;




namespace SistemaRRHH.DAT.Implementacion
{
    public class DepartamentoRepository : GenericRepository<Departamento>, IDepartamentoRepository
    {
        private readonly SisRrhhPónponpuriContext _dbContext;

        public DepartamentoRepository(SisRrhhPónponpuriContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public new async Task<IQueryable<Departamento>> ObtenerTodos()
        {
            // Incluimos al Jefe (Empleado) para mostrar su nombre en la tarjeta
            return _dbContext.Departamentos
                .Include(d => d.IdJefeNavigation)
                .AsQueryable();
        }
    }
}
