using Microsoft.AspNetCore.Mvc;

namespace DosyaYonetim.UI.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
