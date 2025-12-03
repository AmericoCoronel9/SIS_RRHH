using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using SistemaRRHH.Entity;

namespace SistemaRRHH.BLL.Interfaces
{
    public interface IUsuarioServic
    {
        Task<Usuario> ValidarCredenciales(string username, string clave);
    }
}
