using Microsoft.AspNetCore.Mvc;

namespace DosyaYonetim.UI.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
