namespace DosyaYonetim.API.Models
{
    public class Folder : BaseEntity
    {
        public string Name { get; set; }

        // Öz-yinelemeli (Recursive) İlişki: Bir klasörün bir üst klasörü olabilir
        public int? ParentFolderId { get; set; }
        public Folder? ParentFolder { get; set; }

        // Bir klasörün sahibi olan kullanıcı
        public string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        // Bir klasörün içinde birden fazla alt klasör ve dosya olabilir
        public ICollection<Folder>? SubFolders { get; set; }
        public ICollection<Document>? Documents { get; set; }
    }
}