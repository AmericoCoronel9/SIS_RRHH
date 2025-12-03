using SistemaRRHH.Entity;

namespace SistemaRrhhWeb.Models
{
    public class VMHistorialIndex
    {
        public List<HistorialLaboral> ListaHistorial { get; set; } = new List<HistorialLaboral>();
        public HistorialLaboral NuevoHistorial { get; set; } = new HistorialLaboral();
    }
}
