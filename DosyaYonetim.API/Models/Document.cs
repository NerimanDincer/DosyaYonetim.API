namespace DosyaYonetim.API.Models
{
    public class Document : BaseEntity
    {
        public string Name { get; set; }
        public string Extension { get; set; } // .pdf, .docx, .png vb.
        public long Size { get; set; } // Dosya boyutu (byte cinsinden)
        public string Path { get; set; } // Sunucudaki kayıtlı yolu

        // Bu dosya hangi klasörün içinde? (Null ise ana dizindedir)
        public int? FolderId { get; set; }
        public Folder? Folder { get; set; }

        // Bu dosyayı kim yükledi?
        public string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}