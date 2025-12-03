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
    public class DepartamentoService : IDepartamentoService
    {
        private readonly IDepartamentoRepository _repoDepartamento;
        private readonly IGenericRepository<Empleado> _repoEmpleado;

        public DepartamentoService(IDepartamentoRepository repoDepartamento, IGenericRepository<Empleado> repoEmpleado)
        {
            _repoDepartamento = repoDepartamento;
            _repoEmpleado = repoEmpleado;
        }

        public async Task<List<Departamento>> ObtenerTodos()
        {
            var query = await _repoDepartamento.ObtenerTodos();
            return await query.ToListAsync();
        }

        public async Task<Departamento> ObtenerPorId(int id)
        {
            return await _repoDepartamento.Obtener(id);
        }

        public async Task<bool> Crear(Departamento departamento)
        {
            // Validar si es null
            if (departamento == null) throw new ArgumentNullException("El departamento no puede ser nulo");

            departamento.Estado = "Activo";
            // Eliminamos FechaCreacion porque no existe en la tabla Departamentos
            return await _repoDepartamento.Insertar(departamento);
        }

        public async Task<bool> Editar(Departamento departamento)
        {
            return await _repoDepartamento.Actualizar(departamento);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _repoDepartamento.Eliminar(id);
        }

        public async Task<List<Empleado>> ObtenerEmpleadosParaJefe()
        {
            var query = await _repoEmpleado.ObtenerTodos();
            return await query.Where(e => e.EstadoLaboral == "Activo").ToListAsync();
        }
    }
}
