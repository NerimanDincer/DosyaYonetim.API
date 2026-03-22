namespace DosyaYonetim.API.DTOs
{
    public class DocumentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Extension { get; set; }
        public long Size { get; set; }
        public string Path { get; set; }
        public int? FolderId { get; set; }
        public DateTime Created { get; set; }
    }
}