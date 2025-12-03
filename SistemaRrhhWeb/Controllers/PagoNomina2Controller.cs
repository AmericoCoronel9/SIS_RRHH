using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaRRHH.BLL.Implementacion;
using SistemaRRHH.Entity;
using SistemaRrhhWeb.Models;


namespace SistemaRrhhWeb.Controllers
{
    [Authorize]
    public class PagoNomina2Controller : Controller
    {
        private readonly IPagoNomina2Service _service;
        private readonly SistemaRRHH.BLL.Interfaces.IEmpleadoService _empleadoService;

        public PagoNomina2Controller(IPagoNomina2Service service, SistemaRRHH.BLL.Interfaces.IEmpleadoService empleadoService)
        {
            _service = service;
            _empleadoService = empleadoService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var modelo = new VMPagoNomina2Master();
            try
            {
                modelo.ListaPeriodos = await _service.ListarPeriodos();
                modelo.ListaConceptos = await _service.ListarConceptos();

                // Cargar pagos del último periodo abierto
                if (modelo.ListaPeriodos.Any())
                {
                    var ultimo = modelo.ListaPeriodos.First().IdPeriodo;
                    var todosPagos = await _service.ListarPagos();
                    modelo.ListaPagos = todosPagos.Where(x => x.IdPeriodo == ultimo).ToList();
                    ViewBag.PeriodoActual = $"{modelo.ListaPeriodos.First().Anio}-{modelo.ListaPeriodos.First().Mes}";
                }

                // Dropdowns
                var empleados = await _empleadoService.ObtenerTodos();
                ViewBag.Empleados = new SelectList(empleados.Select(e => new { Id = e.IdEmpleado, Nombre = $"{e.Nombres} {e.ApellidoPaterno}" }), "Id", "Nombre");

                var periodosOpen = modelo.ListaPeriodos.Where(p => p.Estado == "Abierto");
                ViewBag.PeriodosCombo = new SelectList(periodosOpen.Select(p => new { Id = p.IdPeriodo, Nombre = $"{p.Anio}-{p.Mes}" }), "Id", "Nombre");
            }
            catch (Exception ex) { ViewBag.Error = ex.Message; }

            return View(modelo);
        }

        [HttpPost]
        public async Task<IActionResult> Calcular(int idEmpleado, int idPeriodo, decimal sueldoBase)
        {
            await _service.CalcularYGuardar(idEmpleado, idPeriodo, sueldoBase);
            return RedirectToAction("Index");
        }

        [HttpPost] public async Task<IActionResult> CrearPeriodo(PeriodosNomina p) { await _service.CrearPeriodo(p); return RedirectToAction("Index"); }
        [HttpPost] public async Task<IActionResult> CrearConcepto(ConceptosNomina c) { await _service.CrearConcepto(c); return RedirectToAction("Index"); }
        [HttpPost] public async Task<IActionResult> EliminarPago(int id) { await _service.EliminarGenerico("Pago", id); return RedirectToAction("Index"); }
        [HttpPost] public async Task<IActionResult> EliminarConcepto(int id) { await _service.EliminarGenerico("Concepto", id); return RedirectToAction("Index"); }

        [HttpGet]
        public async Task<IActionResult> VerDetalle(int id)
        {
            var det = await _service.VerDetalle(id);
            return Json(new
            {
                success = true,
                data = det.Select(d => new {
                    concepto = d.IdConceptoNavigation?.Nombre ?? "Manual",
                    tipo = d.IdConceptoNavigation?.Tipo ?? "General",
                    monto = d.Monto
                })
            });
        }
    }
}
