namespace FilePortal.Models
{
    // Kullanıcının klasörü. ParentFolderId boşsa klasör ana dizindedir, doluysa başka bir klasörün içindedir.
    public class Folder : BaseEntity
    {
        public string Name { get; set; }

        public int? ParentFolderId { get; set; }
        public Folder ParentFolder { get; set; }
        public List<Folder> SubFolders { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }

        public List<FileItem> Files { get; set; }
    }
}
