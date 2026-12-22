namespace FilePortal.Models
{
    // İşlem geçmişi: kim, ne zaman, ne yaptı. Tarih olarak BaseEntity'deki Created kullanılır.
    public class ActivityLog : BaseEntity
    {
        public string Action { get; set; }
        public string Description { get; set; }

        public string? UserId { get; set; }
        public AppUser User { get; set; }
    }
}
