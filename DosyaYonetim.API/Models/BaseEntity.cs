namespace DosyaYonetim.API.Models
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime Created { get; set; } = DateTime.Now;
        public DateTime? Updated { get; set; }

        // Vizeden kalan ve Controller'ların aradığı o özellik:
        public bool IsActive { get; set; } = true;

        // Yumuşak Silme (Soft Delete) Alanları
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // Favorilere Ekleme Alanı
        public bool IsStarred { get; set; } = false;
    }
}