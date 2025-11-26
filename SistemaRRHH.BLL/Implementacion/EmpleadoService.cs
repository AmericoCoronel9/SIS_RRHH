using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaRRHH.BLL.Interfaces;
using SistemaRRHH.DAT.Interfaces;
using SistemaRRHH.Entity;
using System;

namespace SistemaRRHH.BLL.Implementacion
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly IGenericRepository<Empleado> _repoEmpleado;
        private readonly IGenericRepository<Cargo> _repoCargo;
        private readonly IGenericRepository<Departamento> _repoDepartamento;

        public EmpleadoService(
            IGenericRepository<Empleado> repoEmpleado,
            IGenericRepository<Cargo> repoCargo,
            IGenericRepository<Departamento> repoDepartamento)
        {
            _repoEmpleado = repoEmpleado;
            _repoCargo = repoCargo;
            _repoDepartamento = repoDepartamento;
        }

        public async Task<List<Empleado>> ObtenerTodos()
        {
            // Obtenemos el IQueryable del repositorio
            var query = await _repoEmpleado.ObtenerTodos();

            // Agregamos los Includes aquí (Capa de Negocio enriqueciendo la consulta)
            return await query
                .Include(c => c.IdCargoNavigation)
                .Include(d => d.IdDepartamentoNavigation)
                .ToListAsync();
        }

        public async Task<List<Empleado>> BuscarPorNombre(string nombre)
        {
            var query = await _repoEmpleado.Consultar(e =>
                e.Nombres.Contains(nombre) || e.ApellidoPaterno.Contains(nombre));

            return await query
                .Include(c => c.IdCargoNavigation)
                .Include(d => d.IdDepartamentoNavigation)
                .ToListAsync();
        }

        public async Task<bool> Crear(Empleado empleado)
        {
            // 1. Validar que el DNI no exista ya
            var existe = await _repoEmpleado.Consultar(e => e.Dni == empleado.Dni);
            if (existe.Any()) throw new Exception("El DNI ya existe en el sistema.");

            // 2. CORRECCIÓN DE FECHA
            // Si tu propiedad en la entidad es 'DateOnly', usa la Opción A.
            // Si es 'DateTime', usa la Opción B.

            // OPCIÓN A (Para DateOnly - Lo más probable si te daba error):
            if (empleado.FechaIngreso == default)
            {
                // Convertimos el DateTime actual a DateOnly
                empleado.FechaIngreso = DateOnly.FromDateTime(DateTime.Now);
            }

            /* // OPCIÓN B (Para DateTime Clásico):
            if (empleado.FechaIngreso == default(DateTime))
            {
                empleado.FechaIngreso = DateTime.Now;
            }
            */

            // 3. Valores por defecto
            empleado.EstadoLaboral = "Activo";

            return await _repoEmpleado.Insertar(empleado);
        }

        public async Task<bool> Editar(Empleado empleado)
        {
            return await _repoEmpleado.Actualizar(empleado);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _repoEmpleado.Eliminar(id);
        }

        public async Task<Empleado> ObtenerPorId(int id)
        {
            return await _repoEmpleado.Obtener(id);
        }

        public async Task<List<Cargo>> ObtenerListaCargos()
        {
            var query = await _repoCargo.ObtenerTodos();
            // Aseguramos traer solo los activos
            return await query.Where(x => x.Estado == "activo").ToListAsync();
        }

        public async Task<List<Departamento>> ObtenerListaDepartamentos()
        {
            var query = await _repoDepartamento.ObtenerTodos();
            // Aseguramos traer solo los activos
            return await query.Where(x => x.Estado == "activo").ToListAsync();
        }

    }
}
