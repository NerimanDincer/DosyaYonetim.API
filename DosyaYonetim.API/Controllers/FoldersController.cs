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
            await _repository.SaveAsync();

            return Ok("Klasör başarıyla oluşturuldu.");
        }

        // 1. Belirli Bir ID'ye Göre Klasör Getirme (GET by ID)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFolderById(int id)
        {
            var folder = await _repository.GetByIdAsync(id);
            if (folder == null)
            {
                return NotFound("Klasör bulunamadı."); // 404 Not Found döner
            }
            return Ok(folder); // 200 OK ile veriyi döner
        }

        // 2. Var Olan Bir Klasörü Güncelleme (PUT)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFolder(int id, [FromBody] FolderDto folderDto)
        {
            var existingFolder = await _repository.GetByIdAsync(id);
            if (existingFolder == null)
            {
                return NotFound("Güncellenecek klasör bulunamadı.");
            }

            // Klasörün sadece adını güncelliyoruz
            existingFolder.Name = folderDto.Name;

            // Repository'deki Update metodunu çağırıyoruz (Async değil!)
            _repository.Update(existingFolder);

            // Değişiklikleri veri tabanına kaydediyoruz
            await _repository.SaveAsync();

            return Ok("Klasör başarıyla güncellendi.");
        }

        // 3. Klasörü Veri Tabanından Silme (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFolder(int id)
        {
            var folder = await _repository.GetByIdAsync(id);
            if (folder == null)
            {
                return NotFound("Silinecek klasör bulunamadı.");
            }

            // Repository'deki Remove metodunu çağırıyoruz (Async değil!)
            _repository.Remove(folder);

            // Silme işlemini veri tabanına yansıtıyoruz
            await _repository.SaveAsync();

            return Ok("Klasör başarıyla silindi.");
        }
    }
}