using SistemaRRHH.Entity;

namespace SistemaRrhhWeb.Models
{
    public class VMContactoIndex
    {
        public List<ContactosEmergencium> ListaContactos { get; set; } = new List<ContactosEmergencium>();
        public ContactosEmergencium NuevoContacto { get; set; } = new ContactosEmergencium();
    }
}
