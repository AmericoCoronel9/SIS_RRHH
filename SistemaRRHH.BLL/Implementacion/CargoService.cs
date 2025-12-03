using SistemaRRHH.BLL.Interfaces;
using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaRRHH.DAT.Interfaces;
using Microsoft.EntityFrameworkCore;



namespace SistemaRRHH.BLL.Implementacion
{
    public class CargoService : ICargoService
    {
        private readonly ICargoRepository _repoCargo;

        public CargoService(ICargoRepository repoCargo)
        {
            _repoCargo = repoCargo;
        }

        public async Task<List<Cargo>> ObtenerTodos()
        {
            var query = await _repoCargo.ObtenerTodos();
            return await query.OrderBy(c => c.Nombre).ToListAsync();
        }

        public async Task<Cargo> ObtenerPorId(int id)
        {
            return await _repoCargo.Obtener(id);
        }

        public async Task<bool> Crear(Cargo cargo)
        {
            if (cargo == null) throw new ArgumentNullException("El cargo no puede ser nulo");

            // Reglas de negocio por defecto
            cargo.Estado = "Activo";
            cargo.FechaCreacion = DateTime.Now; // Cargo SÍ tiene FechaCreacion en la BD

            return await _repoCargo.Insertar(cargo);
        }

        public async Task<bool> Editar(Cargo cargo)
        {
            // Opcional: Validar que el ID exista antes de actualizar
            return await _repoCargo.Actualizar(cargo);
        }

        public async Task<bool> Eliminar(int id)
        {
            return await _repoCargo.Eliminar(id);
        }
    }
}
