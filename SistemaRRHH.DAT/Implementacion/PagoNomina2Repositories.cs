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
    // --- INTERFACES ESPECÍFICAS ---
    public interface IPagoNominaRepository : IGenericRepository<Nomina> { }
    public interface IPagoPeriodoRepository : IGenericRepository<PeriodosNomina> { }
    public interface IPagoConceptoRepository : IGenericRepository<ConceptosNomina> { }
    public interface IPagoDetalleRepository : IGenericRepository<DetalleNomina>
    {
        Task<List<DetalleNomina>> ObtenerPorNomina(int idNomina);
    }

    // --- IMPLEMENTACIONES ---
    public class PagoNominaRepository : GenericRepository<Nomina>, IPagoNominaRepository
    {
        private readonly SisRrhhPónponpuriContext _context;
        public PagoNominaRepository(SisRrhhPónponpuriContext context) : base(context) { _context = context; }

        public new async Task<IQueryable<Nomina>> ObtenerTodos()
        {
            return _context.Nominas
                .Include(n => n.IdEmpleadoNavigation)
                .Include(n => n.IdPeriodoNavigation)
                .AsQueryable();
        }
    }

    public class PagoPeriodoRepository : GenericRepository<PeriodosNomina>, IPagoPeriodoRepository
    {
        public PagoPeriodoRepository(SisRrhhPónponpuriContext context) : base(context) { }
    }

    public class PagoConceptoRepository : GenericRepository<ConceptosNomina>, IPagoConceptoRepository
    {
        public PagoConceptoRepository(SisRrhhPónponpuriContext context) : base(context) { }
    }

    public class PagoDetalleRepository : GenericRepository<DetalleNomina>, IPagoDetalleRepository
    {
        private readonly SisRrhhPónponpuriContext _context;
        public PagoDetalleRepository(SisRrhhPónponpuriContext context) : base(context) { _context = context; }

        public async Task<List<DetalleNomina>> ObtenerPorNomina(int idNomina)
        {
            return await _context.DetalleNominas
                .Include(d => d.IdConceptoNavigation)
                .Where(d => d.IdNomina == idNomina)
                .ToListAsync();
        }
    }
}
