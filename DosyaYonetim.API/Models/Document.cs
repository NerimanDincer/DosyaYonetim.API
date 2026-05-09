namespace DosyaYonetim.API.Models
{
    public class Document : BaseEntity
    {
        public string Name { get; set; }
        public string Extension { get; set; }
        public long Size { get; set; }
        public string Path { get; set; }

        public int? FolderId { get; set; }
        public Folder? Folder { get; set; }

        public string AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
    }
}