namespace FilePortal.ViewModels
{
    public class ActivityLogModel : BaseModel
    {
        public string Action { get; set; }
        public string Description { get; set; }

        // AutoMapper User.FullName'den otomatik doldurur
        public string? UserFullName { get; set; }
    }
}
