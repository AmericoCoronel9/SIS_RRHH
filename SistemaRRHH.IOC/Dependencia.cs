using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaRRHH.DAT.DBContext;
using Microsoft.EntityFrameworkCore;
using SistemaRRHH.DAT.Implementacion;
using SistemaRRHH.DAT.Interfaces;
using SistemaRRHH.BLL.Implementacion;
using SistemaRRHH.BLL.Interfaces;


namespace SistemaRRHH.IOC
{
    public static  class Dependencia
    {
        public static void InyectarDependencia(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Configuración de la Base de Datos
            services.AddDbContext<SisRrhhPónponpuriContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("CadenaSQL"));
            });

            // 2. Inyección del Repositorio Genérico
            // Nota: Al usar <T>, se usa typeof() para decirle que acepte cualquier clase.
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            // 3. Inyección de Repositorios Específicos
            services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();

            // 4. Inyección de Servicios (Lógica de Negocio)
            services.AddScoped<IEmpleadoService, EmpleadoService>();

            services.AddScoped<IUsuarioServic, UsuarioService>();
            services.AddScoped<IDepartamentoService, DepartamentoService>();
            services.AddScoped<IDepartamentoRepository, DepartamentoRepository>();
            services.AddScoped<ICargoRepository, CargoRepository>();
            services.AddScoped<ICargoService, CargoService>();
            services.AddScoped<IContactoRepository, ContactoRepository>();
            services.AddScoped<IContactoService, ContactoService>();
            services.AddScoped<IHistorialRepository, HistorialRepository>();
            services.AddScoped<IHistorialService, HistorialService>();
            // 1. LOS AYUDANTES (Repositorios) - ¡Obligatorios!

            services.AddScoped<IHorarioRepository, HorarioRepository>();
            services.AddScoped<IHorarioService, HorarioService>();
            services.AddScoped<IAsistenciaRepository, AsistenciaRepository>();
            services.AddScoped<IEmpleadoHorarioRepository, EmpleadoHorarioRepository>();
            services.AddScoped<IAsistenciaService, AsistenciaService>();

            // --- MÓDULO PAGO NOMINA 2.0 ---
            services.AddScoped<IPagoNominaRepository, PagoNominaRepository>();
            services.AddScoped<IPagoPeriodoRepository, PagoPeriodoRepository>();
            services.AddScoped<IPagoConceptoRepository, PagoConceptoRepository>();
            services.AddScoped<IPagoDetalleRepository, PagoDetalleRepository>();

            // SERVICIO MAESTRO
            services.AddScoped<IPagoNomina2Service, PagoNomina2Service>();








        }
    }
}
