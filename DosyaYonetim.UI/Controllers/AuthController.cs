using Microsoft.AspNetCore.Mvc;

namespace DosyaYonetim.UI.Controllers
{
    public class AuthController : Controller
    {
        // Kullanıcıya giriş sayfasını (arayüzü) gösteren metot
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
    }
}