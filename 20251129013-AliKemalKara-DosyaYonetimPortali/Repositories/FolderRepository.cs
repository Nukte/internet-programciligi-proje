using FilePortal.Models;

namespace FilePortal.Repositories
{
    public class FolderRepository : GenericRepository<Folder>
    {
        public FolderRepository(AppDbContext context) : base(context)
        {
        }
    }
}
