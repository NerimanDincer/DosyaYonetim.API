namespace DosyaYonetim.API.Models
{
    public class FileComment : BaseEntity
    {
        public string CommentText { get; set; }

        public int DocumentId { get; set; }
        public Document Document { get; set; }

        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
    }
}