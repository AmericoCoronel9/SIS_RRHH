using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaRRHH.BLL.Interfaces;
using SistemaRrhhWeb.Models;





namespace SistemaRrhhWeb.Controllers
{
    [Authorize]
    public class ContactoController : Controller
    {
        private readonly IContactoService _contactoService;

        public ContactoController(IContactoService contactoService)
        {
            _contactoService = contactoService;
        }

        [HttpGet]
        public async Task<IActionResult> SeccionContacto()
        {
            var modelo = new VMContactoIndex();
            try
            {
                modelo.ListaContactos = await _contactoService.ObtenerTodos();

                var empleados = await _contactoService.ObtenerListaEmpleados();
                ViewBag.Empleados = new SelectList(empleados.Select(e => new {
                    Id = e.IdEmpleado,
                    NombreCompleto = $"{e.CodigoEmpleado} - {e.Nombres} {e.ApellidoPaterno}"
                }), "Id", "NombreCompleto");

                // Lista de parentescos comunes
                ViewBag.Parentescos = new SelectList(new[] { "Padre", "Madre", "Esposo(a)", "Hijo(a)", "Hermano(a)", "Amigo", "Otro" });
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }
            return View("SeccionContacto", modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Obtener(int id)
        {
            var contacto = await _contactoService.ObtenerPorId(id);
            return Json(new { success = true, data = contacto });
        }

        [HttpPost]
        public async Task<IActionResult> Crear(VMContactoIndex modelo)
        {
            await _contactoService.Crear(modelo.NuevoContacto);
            return RedirectToAction("SeccionContacto");
        }

        [HttpPost]
        public async Task<IActionResult> Editar(VMContactoIndex modelo)
        {
            await _contactoService.Editar(modelo.NuevoContacto);
            return RedirectToAction("SeccionContacto");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _contactoService.Eliminar(id);
            return RedirectToAction("SeccionContacto");
        }
    }

}
