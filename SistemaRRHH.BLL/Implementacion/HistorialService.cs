using SistemaRRHH.DAT.Interfaces;
using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaRRHH.BLL.Interfaces;


namespace SistemaRRHH.BLL.Implementacion
{
    public class HistorialService : IHistorialService
    {
        private readonly IHistorialRepository _repoHistorial;
        private readonly IGenericRepository<Empleado> _repoEmpleado;
        private readonly IGenericRepository<Cargo> _repoCargo;
        private readonly IGenericRepository<Departamento> _repoDepto;

        public HistorialService(
            IHistorialRepository repoHistorial,
            IGenericRepository<Empleado> repoEmpleado,
            IGenericRepository<Cargo> repoCargo,
            IGenericRepository<Departamento> repoDepto)
        {
            _repoHistorial = repoHistorial;
            _repoEmpleado = repoEmpleado;
            _repoCargo = repoCargo;
            _repoDepto = repoDepto;
        }

        public async Task<List<HistorialLaboral>> ObtenerTodos()
        {
            var query = await _repoHistorial.ObtenerTodos();
            // Ordenamos por fecha más reciente
            return await query.OrderByDescending(h => h.FechaInicio).ToListAsync();
        }

        public async Task<List<HistorialLaboral>> ObtenerPorEmpleado(int idEmpleado)
        {
            var query = await _repoHistorial.Consultar(h => h.IdEmpleado == idEmpleado);
            return await query
                .Include(h => h.IdCargoNavigation)
                .Include(h => h.IdDepartamentoNavigation)
                .OrderByDescending(h => h.FechaInicio)
                .ToListAsync();
        }

        public async Task<HistorialLaboral> ObtenerPorId(int id)
        {
            return await _repoHistorial.Obtener(id);
        }

        public async Task<bool> Crear(HistorialLaboral historial)
        {
            if (historial == null) throw new ArgumentNullException("El historial es nulo");
            return await _repoHistorial.Insertar(historial);
        }

        public async Task<bool> Editar(HistorialLaboral historial)
        {
            return await _repoHistorial.Actualizar(historial);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _repoHistorial.Eliminar(id);
        }

        public async Task<List<Empleado>> ObtenerEmpleados()
        {
            var q = await _repoEmpleado.ObtenerTodos();
            return await q.Where(e => e.EstadoLaboral == "Activo").ToListAsync();
        }

        public async Task<List<Cargo>> ObtenerCargos()
        {
            var q = await _repoCargo.ObtenerTodos();
            return await q.Where(c => c.Estado == "Activo").ToListAsync();
        }

        public async Task<List<Departamento>> ObtenerDepartamentos()
        {
            var q = await _repoDepto.ObtenerTodos();
            return await q.Where(d => d.Estado == "Activo").ToListAsync();
        }
    }
}
