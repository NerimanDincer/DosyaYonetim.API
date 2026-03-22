using Microsoft.AspNetCore.Identity;

namespace DosyaYonetim.API.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }

        // Bir kullanıcının birden fazla klasörü ve dosyası olabilir
        public ICollection<Folder>? Folders { get; set; }
        public ICollection<Document>? Documents { get; set; }
    }
}