using AutoMapper;
using DosyaYonetim.API.DTOs;
using DosyaYonetim.API.Models;
using DosyaYonetim.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DosyaYonetim.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentsController : ControllerBase
    {
        private readonly IGenericRepository<Document> _repository;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context; // Loglar için DbContext eklendi

        public DocumentsController(IGenericRepository<Document> repository, IMapper mapper, AppDbContext context)
        {
            _repository = repository;
            _mapper = mapper;
            _context = context;
        }

        [HttpGet]
        public IActionResult GetMyDocuments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // Sadece silinmemiş dosyaları getir! (Hoca çöp kutusundakileri burada görmesin)
            var documents = _repository.Where(x => x.AppUserId == userId && !x.IsDeleted).ToList();
            var documentsDto = _mapper.Map<List<DocumentDto>>(documents);

            return Ok(documentsDto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDocument(DocumentDto documentDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var document = _mapper.Map<Document>(documentDto);
            document.AppUserId = userId;
            document.Created = DateTime.Now;
            document.IsActive = true;

            await _repository.AddAsync(document);

            // Log ekliyoruz
            var log = new ActivityLog
            {
                AppUserId = userId,
                Action = "Yeni Dosya Yüklendi",
                ItemType = "Document",
                ItemName = document.Name,
                Timestamp = DateTime.Now
            };
            _context.ActivityLogs.Add(log);

            await _repository.SaveAsync();

            return Ok("Dosya başarıyla sisteme eklendi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null || document.IsDeleted)
            {
                return NotFound("Dosya bulunamadı.");
            }
            return Ok(document);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(int id, [FromBody] DocumentDto documentDto)
        {
            var existingDocument = await _repository.GetByIdAsync(id);
            if (existingDocument == null || existingDocument.IsDeleted)
            {
                return NotFound("Güncellenecek dosya bulunamadı.");
            }

            existingDocument.Name = documentDto.Name;
            existingDocument.FolderId = documentDto.FolderId;
            existingDocument.Path = documentDto.Path;
            existingDocument.Extension = documentDto.Extension;

            _repository.Update(existingDocument);

            // Log ekliyoruz
            var log = new ActivityLog
            {
                AppUserId = existingDocument.AppUserId,
                Action = "Dosya Güncellendi",
                ItemType = "Document",
                ItemName = existingDocument.Name,
                Timestamp = DateTime.Now
            };
            _context.ActivityLogs.Add(log);

            await _repository.SaveAsync();

            return Ok("Dosya başarıyla güncellendi.");
        }

        // 3. Dosyayı Yumuşak Silme (Soft Delete) ve Loglama
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null || document.IsDeleted)
            {
                return NotFound("Silinecek dosya bulunamadı.");
            }

            // Artık Remove() yok, Soft Delete var!
            document.IsDeleted = true;
            document.DeletedAt = DateTime.Now;
            _repository.Update(document);

            // Log ekliyoruz
            var log = new ActivityLog
            {
                AppUserId = document.AppUserId,
                Action = "Dosya Silindi (Çöp Kutusuna Taşındı)",
                ItemType = "Document",
                ItemName = document.Name,
                Timestamp = DateTime.Now
            };
            _context.ActivityLogs.Add(log);

            await _repository.SaveAsync();

            return Ok("Dosya başarıyla çöp kutusuna taşındı.");
        }
    }
}