namespace FilePortal.ViewModels
{
    // Admin ana sayfasındaki sayılar ve son kayıtlar
    public class DashboardModel
    {
        public int UserCount { get; set; }
        public int ActiveUserCount { get; set; }
        public int FileCount { get; set; }
        public int TrashFileCount { get; set; }
        public int FolderCount { get; set; }
        public int ActiveShareCount { get; set; }
        public long TotalSize { get; set; }

        public List<FileModel> LastFiles { get; set; } = new List<FileModel>();
        public List<ActivityLogModel> LastLogs { get; set; } = new List<ActivityLogModel>();
    }
}
