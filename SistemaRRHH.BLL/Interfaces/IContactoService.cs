using SistemaRRHH.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaRRHH.BLL.Interfaces
{
    public interface IContactoService
    {
        Task<List<ContactosEmergencium>> ObtenerTodos();
        Task<ContactosEmergencium> ObtenerPorId(int id);
        Task<bool> Crear(ContactosEmergencium contacto);
        Task<bool> Editar(ContactosEmergencium contacto);
        Task<bool> Eliminar(int id);
        Task<List<Empleado>> ObtenerListaEmpleados();
    }
}
