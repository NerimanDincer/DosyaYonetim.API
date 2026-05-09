using Microsoft.AspNetCore.Mvc;

namespace DosyaYonetim.UI.Controllers
{
    public class FoldersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}