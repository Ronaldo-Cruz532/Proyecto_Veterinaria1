using Microsoft.AspNetCore.Mvc;

namespace Veterinaria.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult RegistroAdministrador()
        {
            return View();
        }
    }
}
