namespace FilePortal.Models
{
    // Dosya paylaşım linki. Linki bilen herkes giriş yapmadan dosyayı indirebilir.
    public class Share : BaseEntity
    {
        public string Token { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int DownloadCount { get; set; }

        public int FileItemId { get; set; }
        public FileItem FileItem { get; set; }
    }
}
