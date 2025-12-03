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
    public class ContactoRepository : GenericRepository<ContactosEmergencium>, IContactoRepository
    {
        private readonly SisRrhhPónponpuriContext _dbContext;

        public ContactoRepository(SisRrhhPónponpuriContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public new async Task<IQueryable<ContactosEmergencium>> ObtenerTodos()
        {
            // Incluimos al Empleado para saber de quién es el contacto
            return _dbContext.ContactosEmergencia
                .Include(c => c.IdEmpleadoNavigation)
                .AsQueryable();
        }
    }
}
