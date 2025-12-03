using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SistemaRRHH.BLL.Interfaces;
using SistemaRRHH.Entity;
using System.Security.Claims;
namespace SistemaRrhhWeb.Controllers
{
    public class AccesoController : Controller
    {
        private readonly IUsuarioServic _usuarioService;

        public AccesoController(IUsuarioServic usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Si ya está logueado, lo mandamos directo al Dashboard
            if (User.Identity!.IsAuthenticated) return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            Usuario usuario = await _usuarioService.ValidarCredenciales(username, password);

            if (usuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos";
                return View();
            }

            // CREAR LA IDENTIDAD DEL USUARIO (La "Cédula" digital)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.Username),
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Role, usuario.IdRolNavigation.Nombre) // Guardamos el Rol
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var properties = new AuthenticationProperties { IsPersistent = true }; // Mantener sesión iniciada

            // INICIAR SESIÓN (Crear Cookie)
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                properties
            );

            return RedirectToAction("Index", "Home"); // O a "Dashboard"
        }

        public async Task<IActionResult> Salir()
        {
            // CERRAR SESIÓN (Borrar Cookie)
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Acceso");
        }
    }
}
