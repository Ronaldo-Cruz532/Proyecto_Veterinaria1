using Microsoft.AspNetCore.Mvc;

namespace Veterinaria.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Administrador()
        {
            return View();
        }
        public IActionResult Recepcionista()
        {
            return View();
        }
        public IActionResult Veterinario()
        {
            return View();
        }
    }
}
