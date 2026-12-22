namespace FilePortal.ViewModels
{
    public class ShareModel : BaseModel
    {
        public string Token { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int DownloadCount { get; set; }

        public int FileItemId { get; set; }

        // MapProfile'da dolduruluyor: paylaşılan dosyanın adı ve sahibi
        public string? FileName { get; set; }
        public string? OwnerName { get; set; }
    }
}
