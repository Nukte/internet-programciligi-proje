using FilePortal.Models;

namespace FilePortal.Repositories
{
    public class ShareRepository : GenericRepository<Share>
    {
        public ShareRepository(AppDbContext context) : base(context)
        {
        }
    }
}
