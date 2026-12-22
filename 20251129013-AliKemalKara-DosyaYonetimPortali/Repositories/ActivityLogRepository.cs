using FilePortal.Models;

namespace FilePortal.Repositories
{
    public class ActivityLogRepository : GenericRepository<ActivityLog>
    {
        public ActivityLogRepository(AppDbContext context) : base(context)
        {
        }

        // Her controller'da aynı 6 satırı yazmamak için log ekleme burada
        public async Task AddLogAsync(string? userId, string action, string description)
        {
            var log = new ActivityLog();
            log.UserId = userId;
            log.Action = action;
            log.Description = description;
            log.IsActive = true;
            log.Created = DateTime.Now;
            log.Updated = DateTime.Now;
            await AddAsync(log);
        }
    }
}
