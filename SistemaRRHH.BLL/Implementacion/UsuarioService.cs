using SistemaRRHH.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SistemaRRHH.DAT.Interfaces;
using SistemaRRHH.Entity;

namespace SistemaRRHH.BLL.Implementacion
{
    public class UsuarioService : IUsuarioServic
    {
        private readonly IGenericRepository<Usuario> _repoUsuario;

        public UsuarioService(IGenericRepository<Usuario> repoUsuario)
        {
            _repoUsuario = repoUsuario;
        }

        public async Task<Usuario> ValidarCredenciales(string username, string clave)
        {
            // Buscamos el usuario por Username y Contraseña
            // NOTA: En un entorno real, la clave debería estar encriptada (SHA256/BCrypt)
            var query = await _repoUsuario.Consultar(u =>
                u.Username == username &&
                u.Contraseña == clave
            );

            // Incluimos el Rol para saber si es Admin, Empleado, etc.
            return await query.Include(r => r.IdRolNavigation).FirstOrDefaultAsync();
        }
    }
}
