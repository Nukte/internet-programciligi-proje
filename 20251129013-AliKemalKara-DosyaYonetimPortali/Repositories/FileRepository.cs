using Microsoft.EntityFrameworkCore;
using FilePortal.Models;

namespace FilePortal.Repositories
{
    public class FileRepository : GenericRepository<FileItem>
    {
        public FileRepository(AppDbContext context) : base(context)
        {
        }

        // Kullanıcının kullandığı toplam alan (byte). Çöp kutusundaki dosyalar da kotadan sayılır.
        public async Task<long> GetUsedSizeAsync(string userId)
        {
            return await _context.Files.Where(f => f.UserId == userId).SumAsync(f => f.Size);
        }
    }
}
