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
    public interface IAsistenciaRepository : IGenericRepository<Asistencia> { }
    public interface IEmpleadoHorarioRepository : IGenericRepository<EmpleadosHorario> { }


     // --- IMPLEMENTACIONES ---

        public class AsistenciaRepository : GenericRepository<Asistencia>, IAsistenciaRepository
        {
            private readonly SisRrhhPónponpuriContext _context;
            public AsistenciaRepository(SisRrhhPónponpuriContext context) : base(context) { _context = context; }

            public new async Task<IQueryable<Asistencia>> ObtenerTodos()
            {
                return _context.Asistencias
                    .Include(a => a.IdEmpleadoNavigation)
                    .OrderByDescending(a => a.Fecha)
                    .ThenByDescending(a => a.HoraEntrada)
                    .AsQueryable();
            }
        }

        public class EmpleadoHorarioRepository : GenericRepository<EmpleadosHorario>, IEmpleadoHorarioRepository
        {
            private readonly SisRrhhPónponpuriContext _context;
            public EmpleadoHorarioRepository(SisRrhhPónponpuriContext context) : base(context) { _context = context; }
        }
    
}
