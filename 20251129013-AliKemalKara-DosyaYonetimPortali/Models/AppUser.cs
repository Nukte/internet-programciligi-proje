using Microsoft.AspNetCore.Identity;

namespace FilePortal.Models
{
    // Identity kullanıcısı. UserName, Email, PasswordHash gibi alanlar IdentityUser'dan gelir,
    // biz sadece projeye özel alanları ekliyoruz.
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public string PhotoUrl { get; set; }

        // Kullanıcının dosya yükleyebileceği toplam alan (MB)
        public int QuotaMB { get; set; }

        // Admin kullanıcıyı pasif yaparsa giriş yapamaz
        public bool IsActive { get; set; }
        public DateTime Created { get; set; }

        public List<Folder> Folders { get; set; }
        public List<FileItem> Files { get; set; }
    }
}
