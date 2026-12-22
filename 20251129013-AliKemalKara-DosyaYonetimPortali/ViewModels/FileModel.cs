namespace FilePortal.ViewModels
{
    public class FileModel : BaseModel
    {
        public string OriginalName { get; set; }
        public string Extension { get; set; }
        public string ContentType { get; set; }
        public long Size { get; set; }

        public int? FolderId { get; set; }
        public string UserId { get; set; }

        // AutoMapper bunları otomatik doldurur: Folder.Name -> FolderName, User.FullName -> UserFullName
        public string? FolderName { get; set; }
        public string? UserFullName { get; set; }
    }
}
