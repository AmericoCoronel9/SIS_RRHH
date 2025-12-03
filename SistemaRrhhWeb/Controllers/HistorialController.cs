using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaRRHH.BLL.Interfaces;
using SistemaRrhhWeb.Models;


namespace SistemaRrhhWeb.Controllers
{
    [Authorize]
    public class HistorialController : Controller
    {
        
        private readonly IHistorialService _historialService;

        public HistorialController(IHistorialService historialService)
        {
            _historialService = historialService;
        }

        [HttpGet]
        public async Task<IActionResult> SeccionHistorial(int? idEmpleadoFiltro)
        {
            var modelo = new VMHistorialIndex();
            try
            {
                if (idEmpleadoFiltro.HasValue)
                    modelo.ListaHistorial = await _historialService.ObtenerPorEmpleado(idEmpleadoFiltro.Value);
                else
                    modelo.ListaHistorial = await _historialService.ObtenerTodos();

                // Cargar Combos
                var empleados = await _historialService.ObtenerEmpleados();
                ViewBag.Empleados = new SelectList(empleados.Select(e => new { Id = e.IdEmpleado, Nombre = $"{e.CodigoEmpleado} - {e.Nombres} {e.ApellidoPaterno}" }), "Id", "Nombre");

                ViewBag.Cargos = new SelectList(await _historialService.ObtenerCargos(), "IdCargo", "Nombre");
                ViewBag.Departamentos = new SelectList(await _historialService.ObtenerDepartamentos(), "IdDepartamento", "Nombre");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View("SeccionHistorial", modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(int id)
        {
            var historial = await _historialService.ObtenerPorId(id);
            return Json(new
            {
                success = true,
                data = historial,
                fechaInicio = historial.FechaInicio.ToString("yyyy-MM-dd"),
                fechaFin = historial.FechaFin?.ToString("yyyy-MM-dd")
            });
        }

        [HttpPost]
        public async Task<IActionResult> Crear(VMHistorialIndex modelo)
        {
            await _historialService.Crear(modelo.NuevoHistorial);
            return RedirectToAction("SeccionHistorial");
        }

        [HttpPost]
        public async Task<IActionResult> Editar(VMHistorialIndex modelo)
        {
            await _historialService.Editar(modelo.NuevoHistorial);
            return RedirectToAction("SeccionHistorial");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _historialService.Eliminar(id);
            return RedirectToAction("SeccionHistorial");
        }
    }
}
