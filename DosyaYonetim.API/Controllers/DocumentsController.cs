using AutoMapper;
using DosyaYonetim.API.DTOs;
using DosyaYonetim.API.Models;
using DosyaYonetim.API.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DosyaYonetim.API.Controllers
{
    [Authorize] // Burası da yaka kartsız girilemez bir alan!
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
            // Kullanıcının ID'sini yakalayıp sadece kendi dosyalarını getiriyoruz
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var documents = _repository.Where(x => x.AppUserId == userId).ToList();
            var documentsDto = _mapper.Map<List<DocumentDto>>(documents);

            return Ok(documentsDto);
        }

        [HttpPost]
        public async Task<IActionResult> AddDocument(DocumentDto documentDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var document = _mapper.Map<Document>(documentDto);
            document.AppUserId = userId; // Dosyanın sahibi
            document.Created = DateTime.Now;
            document.IsActive = true;

            await _repository.AddAsync(document);
            await _repository.SaveAsync();

            return Ok("Dosya bilgisi başarıyla kaydedildi.");
        }
    }
}