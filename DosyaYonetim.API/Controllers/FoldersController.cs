using AutoMapper;
using DosyaYonetim.API.DTOs;
using DosyaYonetim.API.Models;
using DosyaYonetim.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DosyaYonetim.API.Controllers
{
    [Authorize] // Sadece giriş yapan ve Token'ı olan girebilir
    [Route("api/[controller]")]
    [ApiController]
    public class FoldersController : ControllerBase
    {
        private readonly IGenericRepository<Folder> _repository;
        private readonly IMapper _mapper;

        public FoldersController(IGenericRepository<Folder> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetMyFolders()
        {
            // Sadece giriş yapan kullanıcının token'ından ID'sini yakalayıp klasörlerini getiriyoruz
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var folders = _repository.Where(x => x.AppUserId == userId).ToList();
            var foldersDto = _mapper.Map<List<FolderDto>>(folders);

            return Ok(foldersDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFolder(FolderDto folderDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var folder = _mapper.Map<Folder>(folderDto);
            folder.AppUserId = userId; // Klasörün sahibi bu kullanıcı dedik
            folder.Created = DateTime.Now;
            folder.IsActive = true;

            await _repository.AddAsync(folder);
            await _repository.SaveAsync(); // İşte az önce eklediğimiz hayat kurtaran metot!

            return Ok("Klasör başarıyla oluşturuldu.");
        }
    }
}
