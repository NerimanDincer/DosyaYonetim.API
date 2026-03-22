namespace DosyaYonetim.API.Models
{
    public class Folder : BaseEntity
    {
        public string Name { get; set; }

        // Eğer bu klasör başka bir klasörün içindeyse onun ID'si, yoksa null (ana dizin)
        public int? ParentFolderId { get; set; }
        public Folder? ParentFolder { get; set; }

        // Bu klasörü oluşturan kullanıcı
        public string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        // Bir klasörün içinde alt klasörler ve dosyalar olabilir
        public ICollection<Folder>? SubFolders { get; set; }
        public ICollection<Document>? Documents { get; set; }
    }
}