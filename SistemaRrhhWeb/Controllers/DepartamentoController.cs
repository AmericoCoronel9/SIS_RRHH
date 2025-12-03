using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaRrhhWeb.Models;

using SistemaRRHH.BLL.Interfaces;


namespace SistemaRrhhWeb.Controllers
{
    [Authorize]
    public class DepartamentoController : Controller
    {
        private readonly IDepartamentoService _departamentoService;

        public DepartamentoController(IDepartamentoService departamentoService)
        {
            _departamentoService = departamentoService;
        }

        // El método se llama "SeccionDepartamento" (tu URL será /Departamento/SeccionDepartamento)
        [HttpGet]
        public async Task<IActionResult> SeccionDepartamento()
        {
            var modelo = new VMDepartamentoIndex();
            try
            {
                modelo.ListaDepartamentos = await _departamentoService.ObtenerTodos();

                var empleados = await _departamentoService.ObtenerEmpleadosParaJefe();

                ViewBag.Jefes = new SelectList(empleados.Select(e => new {
                    Id = e.IdEmpleado,
                    NombreCompleto = $"{e.Nombres} {e.ApellidoPaterno}"
                }), "Id", "NombreCompleto");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            // CORRECCIÓN IMPORTANTE:
            // Le decimos explícitamente que use la vista llamada "Departamento"
            // que está en la carpeta Views/Departamento/Departamento.cshtml
            return View("Departamento", modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(int id)
        {
            var dep = await _departamentoService.ObtenerPorId(id);
            return Json(new { success = true, data = dep });
        }

        [HttpPost]
        public async Task<IActionResult> Crear(VMDepartamentoIndex modelo)
        {
            await _departamentoService.Crear(modelo.NuevoDepartamento);
            return RedirectToAction("SeccionDepartamento");
        }

        [HttpPost]
        public async Task<IActionResult> Editar(VMDepartamentoIndex modelo)
        {
            await _departamentoService.Editar(modelo.NuevoDepartamento);
            return RedirectToAction("SeccionDepartamento");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _departamentoService.Eliminar(id);
            return RedirectToAction("SeccionDepartamento");
        }

    }
}
