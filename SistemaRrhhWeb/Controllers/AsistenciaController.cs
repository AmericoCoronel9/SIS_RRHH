using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaRRHH.BLL.Implementacion;
using SistemaRRHH.BLL.Interfaces;
using SistemaRRHH.Entity;

namespace SistemaRrhhWeb.Controllers
{
    [Authorize]
    public class AsistenciaController : Controller
    {
        private readonly IAsistenciaService _asistenciaService;
        private readonly IEmpleadoService _empleadoService;
        private readonly IHorarioService _horarioService;

        public AsistenciaController(
            IAsistenciaService asistenciaService,
            IEmpleadoService empleadoService,
            IHorarioService horarioService)
        {
            _asistenciaService = asistenciaService;
            _empleadoService = empleadoService;
            _horarioService = horarioService;
        }

        public async Task<IActionResult> SeccionAsistencia()
        {
            // Por defecto mostramos los registros de HOY
            var lista = await _asistenciaService.ObtenerHistorialDiario(DateTime.Today);

            // Listas para asignar horarios o filtrar
            var empleados = await _empleadoService.ObtenerTodos();
            ViewBag.Empleados = new SelectList(empleados.Select(e => new { Id = e.IdEmpleado, Nombre = $"{e.CodigoEmpleado} - {e.Nombres} {e.ApellidoPaterno}" }), "Id", "Nombre");

            var horarios = await _horarioService.ObtenerTodos();
            ViewBag.Horarios = new SelectList(horarios, "IdHorario", "Nombre");

            return View(lista);
        }

        [HttpPost]
        public async Task<IActionResult> Marcar(int idEmpleado)
        {
            try
            {
                string mensaje = await _asistenciaService.RegistrarMarcacion(idEmpleado);
                TempData["Mensaje"] = mensaje;
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("SeccionAsistencia");
        }

        [HttpPost]
        public async Task<IActionResult> AsignarHorario(int idEmpleado, int idHorario)
        {
            try
            {
                await _asistenciaService.AsignarHorario(idEmpleado, idHorario);
                TempData["Mensaje"] = "Horario asignado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al asignar: " + ex.Message;
            }
            return RedirectToAction("SeccionAsistencia");
        }
    }
}
