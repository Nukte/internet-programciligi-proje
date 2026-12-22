namespace FilePortal.ViewModels
{
    // SignalR ile admin dashboard'una gönderilen bilgi.
    // JavaScript tarafında alan adları küçük harfle başlar: d.count, d.totalSize, d.action ...
    public class HubModel
    {
        // Karttaki yeni sayı (aktif dosya, kullanıcı veya aktif paylaşım sayısı)
        public int Count { get; set; }

        // Sadece dosya olaylarında dolu: toplam kullanılan alan (örn. "12,3 MB")
        public string? TotalSize { get; set; }

        // "Son İşlemler" listesine eklenecek satır
        public string Action { get; set; }
        public string Message { get; set; }
        public string? UserFullName { get; set; }
        public string Created { get; set; }
    }
}
