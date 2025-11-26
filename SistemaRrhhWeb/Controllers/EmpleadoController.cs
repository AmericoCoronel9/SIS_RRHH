using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaRRHH.BLL.Interfaces;
using SistemaRrhhWeb.Models;

namespace SistemaRrhhWeb.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly IEmpleadoService _empleadoService;

        public EmpleadoController(IEmpleadoService empleadoService)
        {
            _empleadoService = empleadoService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string busqueda = "")
        {
            var modelo = new VMEmpleadoIndex();

            try
            {
                // 1. Cargar Empleados
                if (!string.IsNullOrEmpty(busqueda))
                    modelo.ListaEmpleados = await _empleadoService.BuscarPorNombre(busqueda);
                else
                    modelo.ListaEmpleados = await _empleadoService.ObtenerTodos();

                // 2. Listas de Base de Datos (Relaciones)
                ViewBag.Cargos = new SelectList(await _empleadoService.ObtenerListaCargos(), "IdCargo", "Nombre");
                ViewBag.Departamentos = new SelectList(await _empleadoService.ObtenerListaDepartamentos(), "IdDepartamento", "Nombre");

                // 3. Listas Estáticas (Enums de tu Base de Datos)
                ViewBag.Generos = new SelectList(new[] { "Masculino", "Femenino", "Otro" });
                ViewBag.EstadosCiviles = new SelectList(new[] { "Soltero", "Casado", "Divorciado", "Viudo" });
                ViewBag.TiposContrato = new SelectList(new[] { "Indefinido", "Plazo Fijo", "Part Time", "Practicante" });
                ViewBag.Regimenes = new SelectList(new[] { "Privado", "Público", "CAS", "Locación" });
                ViewBag.TiposCuenta = new SelectList(new[] { "Ahorro", "Corriente" });
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View("~/Views/Personal/SeccionEmpleado.cshtml", modelo);
        }


        [HttpPost]
        public async Task<IActionResult> Crear(VMEmpleadoIndex modelo)
        {
            try
            {
                // Enviamos los datos al servicio para guardar
                await _empleadoService.Crear(modelo.NuevoEmpleado);

                // (Opcional) Aquí podrías usar TempData para mostrar un mensaje de éxito
                TempData["Mensaje"] = "Empleado creado correctamente.";
            }
            catch (Exception ex)
            {
                // Si el servicio dice "El DNI ya existe", caerá aquí
                TempData["Error"] = ex.Message;
            }

            // Redirigimos al Index para recargar la tabla
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _empleadoService.Eliminar(id);
                TempData["Mensaje"] = "Empleado eliminado.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Obtener(int id)
        {
            try
            {
                var empleado = await _empleadoService.ObtenerPorId(id);
                if (empleado == null) return NotFound();

                // Retornamos JSON. Importante: Formatear fechas para que el input type="date" las entienda
                return Json(new
                {
                    success = true,
                    data = empleado,
                    fechaNacimiento = empleado.FechaNacimiento.ToString("yyyy-MM-dd"),
                    fechaIngreso = empleado.FechaIngreso.ToString("yyyy-MM-dd")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Guarda los cambios
        [HttpPost]
        public async Task<IActionResult> Editar(VMEmpleadoIndex modelo)
        {
            try
            {
                // Aseguramos que el ID venga correcto
                if (modelo.NuevoEmpleado.IdEmpleado == 0)
                    throw new Exception("ID de empleado no válido.");

                await _empleadoService.Editar(modelo.NuevoEmpleado);
                TempData["Mensaje"] = "Empleado actualizado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al editar: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

    }
}
