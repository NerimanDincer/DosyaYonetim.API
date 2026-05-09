using AutoMapper;
using DosyaYonetim.API.DTOs;
using DosyaYonetim.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DosyaYonetim.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public AuthController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IConfiguration configuration, IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _mapper = mapper;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            // DTO'dan gelen verileri asıl modele aktarıyoruz
            var user = new AppUser
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                FullName = registerDto.FullName
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            // Yönergedeki "Rol (yetki) yönetimi" maddesi için basit bir rol ataması yapıyoruz
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new AppRole { Name = "User" });
            }
            await _userManager.AddToRoleAsync(user, "User");

            return Ok("Kullanıcı başarıyla oluşturuldu.");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            AppUser user = null;

            // 1. Gelen metinde '@' varsa Email'den bul, yoksa UserName'den bul
            if (loginDto.UserName.Contains("@"))
            {
                user = await _userManager.FindByEmailAsync(loginDto.UserName);
            }
            else
            {
                user = await _userManager.FindByNameAsync(loginDto.UserName);
            }

            // 2. Kullanıcı bulunamadıysa
            if (user == null)
            {
                return Unauthorized("Kullanıcı bulunamadı veya şifre hatalı.");
            }

            // 3. Şifreyi kontrol et (DÜZELTME: _signInManager yerine _userManager kullanıyoruz)
            var isPasswordCorrect = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!isPasswordCorrect)
            {
                return Unauthorized("Kullanıcı bulunamadı veya şifre hatalı.");
            }

            // 4. Token içine gömülecek kimlik bilgileri (DÜZELTME: authClaims listesi eklendi)
            var authClaims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            // 5. Token oluşturma işlemleri
            var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["TokenOption:SecurityKey"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["TokenOption:Issuer"],
                audience: _configuration["TokenOption:Audience"],
                expires: DateTime.Now.AddHours(3), // Token 3 saat geçerli olacak
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo
            });
        }
    }
}