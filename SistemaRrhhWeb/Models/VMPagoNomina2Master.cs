using SistemaRRHH.Entity;

namespace SistemaRrhhWeb.Models
{
    public class VMPagoNomina2Master
    {
        // Listas para las Tablas
        public List<Nomina> ListaPagos { get; set; } = new();
        public List<PeriodosNomina> ListaPeriodos { get; set; } = new();
        public List<ConceptosNomina> ListaConceptos { get; set; } = new();

        // Formulario de Cálculo
        public int IdEmpleado { get; set; }
        public int IdPeriodo { get; set; }
        public decimal SueldoBase { get; set; }

        // Campos de Resultado (Visualización)
        public decimal ResIngresos { get; set; }
        public decimal ResDescuentos { get; set; }
        public decimal ResNeto { get; set; }

        // Formularios de Configuración
        public PeriodosNomina NuevoPeriodo { get; set; } = new();
        public ConceptosNomina NuevoConcepto { get; set; } = new();
    }
}
