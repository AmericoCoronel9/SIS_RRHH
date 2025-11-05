using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaRRHH.DAT.DBContext;
using Microsoft.EntityFrameworkCore;
//using SistemaRRHH.DAT.Implementacion;
//using SistemaRRHH.DAT.Interfaces;
//using SistemaRRHH.DLL.Implementacion;
//using SistemaRRHH.DLL.Interfaces;

namespace SistemaRRHH.IOC
{
    public static  class Dependencia
    {
        public static void InyectarDependencia(this IServiceCollection services ,IConfiguration configuration)
        {
            services.AddDbContext<SisRrhhPónponpuriContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("CadenaSQL"));
            });
        }
    }
}
