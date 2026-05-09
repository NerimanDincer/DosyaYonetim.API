namespace DosyaYonetim.API.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;

        // Hangi kullanıcı yaptı?
        public string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        // Ne yaptı? (Örn: "Dosya Yüklendi", "Klasör Silindi", "Dosya Geri Yüklendi")
        public string Action { get; set; }

        // Hangi nesne üzerinde yaptı?
        public string ItemType { get; set; } // "File" veya "Folder"
        public string ItemName { get; set; } // İşlem yapılan dosya/klasör adı

        // Ekstra bilgi (Opsiyonel)
        public string? Details { get; set; }
    }
}