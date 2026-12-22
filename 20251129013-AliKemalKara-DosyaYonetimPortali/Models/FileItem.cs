namespace FilePortal.Models
{
    // Yüklenen dosyanın bilgileri. Dosyanın kendisi diskte "Uploads" klasöründe StoredName adıyla durur.
    // IsActive = false ise dosya çöp kutusundadır.
    public class FileItem : BaseEntity
    {
        public string OriginalName { get; set; }
        public string StoredName { get; set; }
        public string Extension { get; set; }
        public string ContentType { get; set; }
        public long Size { get; set; }

        public int? FolderId { get; set; }
        public Folder Folder { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }

        public List<Share> Shares { get; set; }
    }
}
