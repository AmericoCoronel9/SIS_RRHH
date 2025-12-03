using SistemaRRHH.Entity;

namespace SistemaRrhhWeb.Models
{
    public class VMCargoIndex
    {
        public List<Cargo> ListaCargos { get; set; } = new List<Cargo>();
        public Cargo NuevoCargo { get; set; } = new Cargo();
    }
}
