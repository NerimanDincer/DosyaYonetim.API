namespace DosyaYonetim.API.DTOs
{
    public class FolderDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? ParentFolderId { get; set; }
        public DateTime Created { get; set; }
    }
}