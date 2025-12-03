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
    public class CargoRepository : GenericRepository<Cargo>, ICargoRepository
    {
        private readonly SisRrhhPónponpuriContext _dbContext;

        public CargoRepository(SisRrhhPónponpuriContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
