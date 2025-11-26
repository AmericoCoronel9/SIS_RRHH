using SistemaRRHH.DAT.DBContext;
using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRRHH.DAT.Interfaces;

using Microsoft.EntityFrameworkCore;





namespace SistemaRRHH.DAT.Implementacion
{
    public class EmpleadoRepository : GenericRepository<Empleado> , IEmpleadoRepository
    {
        private readonly SisRrhhPónponpuriContext _dbContext;

        public EmpleadoRepository(SisRrhhPónponpuriContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        // Sobrescribimos el método ObtenerTodos del genérico para incluir relaciones
        public new async Task<IQueryable<Empleado>> ObtenerTodos()
        {
            return _dbContext.Empleados
                .Include(c => c.IdCargoNavigation)        // Trae datos del Cargo
                .Include(d => d.IdDepartamentoNavigation) // Trae datos del Depto
                .AsQueryable();
        }
    }
}
