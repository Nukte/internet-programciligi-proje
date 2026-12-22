namespace FilePortal.Models
{
    // Bütün tabloların ortak alanları. Folder, FileItem, Share ve ActivityLog bu sınıftan türer.
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }
}
