using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaRRHH.BLL.Interfaces;
using SistemaRRHH.Entity;

namespace SistemaRrhhWeb.Controllers
{

    [Authorize]
    public class HorarioController : Controller
    {
        private readonly IHorarioService _horarioService;

        public HorarioController(IHorarioService horarioService)
        {
            _horarioService = horarioService;
        }

        // CAMBIO DE NOMBRE: De Index a SeccionHorario
        public async Task<IActionResult> SeccionHorario()
        {
            var lista = await _horarioService.ObtenerTodos();
            return View(lista); // Busca automáticamente Views/Horario/SeccionHorario.cshtml
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Horario horario, string[] diasSeleccionados)
        {
            if (diasSeleccionados != null && diasSeleccionados.Any())
            {
                horario.DiasLaborales = string.Join(",", diasSeleccionados);
            }

            await _horarioService.Crear(horario);
            return RedirectToAction("SeccionHorario"); // Redirección actualizada
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Horario horario, string[] diasSeleccionados)
        {
            if (diasSeleccionados != null && diasSeleccionados.Any())
            {
                horario.DiasLaborales = string.Join(",", diasSeleccionados);
            }

            await _horarioService.Editar(horario);
            return RedirectToAction("SeccionHorario"); // Redirección actualizada
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _horarioService.Eliminar(id);
            return RedirectToAction("SeccionHorario"); // Redirección actualizada
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(int id)
        {
            var h = await _horarioService.ObtenerPorId(id);
            return Json(new
            {
                success = true,
                data = new
                {
                    h.IdHorario,
                    h.Nombre,
                    HoraEntrada = h.HoraEntrada.ToString(),
                    HoraSalida = h.HoraSalida.ToString(),
                    h.MinutosTolerancia,
                    h.DiasLaborales,
                    h.Estado
                }
            });
        }
    }
}
