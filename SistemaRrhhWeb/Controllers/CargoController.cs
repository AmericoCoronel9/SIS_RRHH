using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaRRHH.BLL.Interfaces;
using SistemaRrhhWeb.Models;


namespace SistemaRrhhWeb.Controllers
{
    [Authorize]
    public class CargoController : Controller
    {   

        private readonly ICargoService _cargoService;

        public CargoController(ICargoService cargoService)
        {
            _cargoService = cargoService;
        }

        [HttpGet]
        public async Task<IActionResult> SeccionCargo()
        {
            var modelo = new VMCargoIndex();
            try
            {
                modelo.ListaCargos = await _cargoService.ObtenerTodos();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View("SeccionCargo", modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(int id)
        {
            var cargo = await _cargoService.ObtenerPorId(id);
            return Json(new { success = true, data = cargo });
        }

        [HttpPost]
        public async Task<IActionResult> Crear(VMCargoIndex modelo)
        {
            await _cargoService.Crear(modelo.NuevoCargo);
            return RedirectToAction("SeccionCargo");
        }

        [HttpPost]
        public async Task<IActionResult> Editar(VMCargoIndex modelo)
        {
            await _cargoService.Editar(modelo.NuevoCargo);
            return RedirectToAction("SeccionCargo");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _cargoService.Eliminar(id);
            return RedirectToAction("SeccionCargo");
        }
    }
}
