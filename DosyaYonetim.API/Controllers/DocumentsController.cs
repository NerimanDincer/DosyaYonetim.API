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

        public DocumentsController(IGenericRepository<Document> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetMyDocuments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var documents = _repository.Where(x => x.AppUserId == userId).ToList();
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
            await _repository.SaveAsync();

            return Ok("Dosya başarıyla sisteme eklendi.");
        }

        // 1. Belirli Bir ID'ye Göre Dosya Getirme (GET by ID)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDocumentById(int id)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
            {
                return NotFound("Dosya bulunamadı.");
            }
            return Ok(document);
        }

        // 2. Var Olan Bir Dosyayı Güncelleme (PUT)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocument(int id, [FromBody] DocumentDto documentDto)
        {
            var existingDocument = await _repository.GetByIdAsync(id);
            if (existingDocument == null)
            {
                return NotFound("Güncellenecek dosya bulunamadı.");
            }

            // Dosyanın adını ve hangi klasörde durduğunu (FolderId) güncelliyoruz
            existingDocument.Name = documentDto.Name;
            existingDocument.FolderId = documentDto.FolderId;

            // Eğer uzantı ve yol da dışarıdan geliyorsa onları da güncelleyebiliriz
            existingDocument.Path = documentDto.Path;
            existingDocument.Extension = documentDto.Extension;

            _repository.Update(existingDocument);
            await _repository.SaveAsync();

            return Ok("Dosya başarıyla güncellendi.");
        }

        // 3. Dosyayı Veri Tabanından Silme (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var document = await _repository.GetByIdAsync(id);
            if (document == null)
            {
                return NotFound("Silinecek dosya bulunamadı.");
            }

            _repository.Remove(document);
            await _repository.SaveAsync();

            return Ok("Dosya başarıyla silindi.");
        }
    }
}