namespace FilePortal.ViewModels
{
    // "Dosyalarım" sayfasının modeli
    public class MyFilesModel
    {
        // Açık olan klasör (ana dizindeyse null)
        public FolderModel? CurrentFolder { get; set; }

        // Üstteki yol: Dosyalarım > Belgeler > 2026
        public List<FolderModel> Path { get; set; } = new List<FolderModel>();

        public List<FolderModel> Folders { get; set; } = new List<FolderModel>();
        public List<FileModel> Files { get; set; } = new List<FileModel>();

        public long UsedSize { get; set; }
        public int QuotaMB { get; set; }

        // Kota çubuğunun yüzdesi (en fazla 100)
        public double QuotaPercent
        {
            get
            {
                long quotaBytes = QuotaMB * 1024L * 1024;
                double percent = UsedSize * 100.0 / quotaBytes;
                return Math.Min(100, percent);
            }
        }
    }
}
