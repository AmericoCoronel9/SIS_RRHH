using Microsoft.AspNetCore.Mvc;

namespace SistemaRrhhWeb.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult dashboard()
        {
            return View();
        }
    }
}
