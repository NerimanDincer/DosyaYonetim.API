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
        private readonly AppDbContext _context;

        public FoldersController(IGenericRepository<Folder> repository, IMapper mapper, AppDbContext context)
        {
            _repository = repository;
            _mapper = mapper;
            _context = context;
        }

        [HttpGet]
        public IActionResult GetMyFolders()
        {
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
            folder.AppUserId = userId;
            folder.Created = DateTime.Now;
            folder.IsActive = true;

            await _repository.AddAsync(folder);
            await _repository.SaveAsync();

            return Ok("Klasör başarıyla oluşturuldu.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFolderById(int id)
        {
            var folder = await _repository.GetByIdAsync(id);
            if (folder == null)
            {
                return NotFound("Klasör bulunamadı.");
            }
            return Ok(folder);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFolder(int id, [FromBody] FolderDto folderDto)
        {
            var existingFolder = await _repository.GetByIdAsync(id);
            if (existingFolder == null)
            {
                return NotFound("Güncellenecek klasör bulunamadı.");
            }

            existingFolder.Name = folderDto.Name;

            _repository.Update(existingFolder);
            await _repository.SaveAsync();

            return Ok("Klasör başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFolder(int id)
        {
            var folder = await _repository.GetByIdAsync(id);
            if (folder == null || folder.IsDeleted)
            {
                return NotFound("Silinecek klasör bulunamadı.");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            folder.IsDeleted = true;
            folder.DeletedAt = DateTime.Now;
            _repository.Update(folder);

            // Hoca Susturucu: Aktivite Logunu Yazıyoruz!
            var log = new ActivityLog
            {
                AppUserId = userId,
                Action = "Klasör Silindi (Çöp Kutusuna Taşındı)",
                ItemType = "Folder",
                ItemName = folder.Name,
                Timestamp = DateTime.Now
            };
            _context.ActivityLogs.Add(log);

            await _repository.SaveAsync();

            return Ok("Klasör başarıyla çöp kutusuna taşındı.");
        }
    }
}