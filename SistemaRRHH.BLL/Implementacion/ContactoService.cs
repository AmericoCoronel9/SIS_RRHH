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
    public class ContactoService : IContactoService
    {
        private readonly IContactoRepository _repoContacto;
        private readonly IGenericRepository<Empleado> _repoEmpleado;

        public ContactoService(IContactoRepository repoContacto, IGenericRepository<Empleado> repoEmpleado)
        {
            _repoContacto = repoContacto;
            _repoEmpleado = repoEmpleado;
        }

        public async Task<List<ContactosEmergencium>> ObtenerTodos()
        {
            var query = await _repoContacto.ObtenerTodos();
            return await query.OrderBy(c => c.IdEmpleadoNavigation.Nombres).ToListAsync();
        }

        public async Task<ContactosEmergencium> ObtenerPorId(int id)
        {
            return await _repoContacto.Obtener(id);
        }

        public async Task<bool> Crear(ContactosEmergencium contacto)
        {
            if (contacto == null) throw new ArgumentNullException("El contacto no puede ser nulo");
            return await _repoContacto.Insertar(contacto);
        }

        public async Task<bool> Editar(ContactosEmergencium contacto)
        {
            return await _repoContacto.Actualizar(contacto);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _repoContacto.Eliminar(id);
        }

        public async Task<List<Empleado>> ObtenerListaEmpleados()
        {
            var query = await _repoEmpleado.ObtenerTodos();
            return await query.Where(e => e.EstadoLaboral == "Activo").ToListAsync();
        }
    }
}
