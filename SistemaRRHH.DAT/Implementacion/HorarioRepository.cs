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
    public class HorarioRepository : GenericRepository<Horario>, IHorarioRepository
    {
        private readonly SisRrhhPónponpuriContext _context;

        public HorarioRepository(SisRrhhPónponpuriContext context) : base(context)
        {
            _context = context;
        }
    }
}
