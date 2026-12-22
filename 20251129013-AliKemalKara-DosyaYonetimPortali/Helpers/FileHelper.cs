namespace FilePortal.Helpers
{
    // Dosya işlemleri için küçük yardımcı metotlar
    public static class FileHelper
    {
        // Yüklenebilecek en büyük dosya: 20 MB
        public const long MaxFileSize = 20 * 1024 * 1024;

        // Sadece bu uzantılar yüklenebilir (.exe gibi çalıştırılabilir dosyalar engellenir)
        public static readonly string[] AllowedExtensions =
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".csv",
            ".jpg", ".jpeg", ".png", ".gif", ".webp", ".zip", ".rar", ".7z", ".mp3", ".mp4"
        };

        // 1536 -> "1,5 KB" gibi okunabilir boyut
        public static string FormatSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB" };
            double value = bytes;
            int i = 0;

            while (value >= 1024 && i < units.Length - 1)
            {
                value = value / 1024;
                i++;
            }
            return value.ToString("0.##") + " " + units[i];
        }

        // Dosyalar wwwroot dışında "Uploads" klasöründe tutulur, böylece adresle doğrudan açılamaz
        public static string GetUploadPath(IWebHostEnvironment env, string storedName)
        {
            var folder = Path.Combine(env.ContentRootPath, "Uploads");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, storedName);
        }

        public static void DeleteFromDisk(IWebHostEnvironment env, string storedName)
        {
            var path = GetUploadPath(env, storedName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
