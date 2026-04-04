using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DosyaYonetim.API.Models;

namespace DosyaYonetim.API.Controllers
{
    // Sadece giriş yapmış olmak yeterli (Rol kontrolünü finale sakladık!)
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public AdminController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        // Sistemdeki Tüm Kullanıcıları Listeleme Metodu
        [HttpGet("all-users")]
        public async Task<IActionResult> GetAllUsers()
        {
            // Veri tabanındaki tüm kullanıcıları (şifreleri hariç, sadece ID, İsim ve Mail) listeliyoruz
            var users = await _userManager.Users
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email
                })
                .ToListAsync();

            return Ok(users);
        }
    }
}