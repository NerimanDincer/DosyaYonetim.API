using Microsoft.AspNetCore.Mvc;

namespace DosyaYonetim.UI.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Folders()
        {
            return View();
        }
        public IActionResult Documents()
        {
            return View();
        }
    }
}
