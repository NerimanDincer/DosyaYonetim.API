namespace DosyaYonetim.API.Models
{
    public class FileShare : BaseEntity
    {
        public int DocumentId { get; set; }
        public Document Document { get; set; }

        // Kime paylaşıldı?
        public string SharedWithUserId { get; set; }
        public AppUser SharedWithUser { get; set; }

        // Sadece okuyabilir mi, değiştirebilir mi? (Read / Write)
        public string PermissionType { get; set; }
    }
}