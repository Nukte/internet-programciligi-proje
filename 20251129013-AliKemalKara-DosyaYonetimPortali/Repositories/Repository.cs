using _20251129013_AliKemalKara_DosyaYonetimPortali.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _set;

        public Repository(AppDbContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        // Ortak sorgu hazırlığı: istenen ilişkili tabloları (Include) ve filtreyi (Where) ekler
        private IQueryable<T> Sorgu(Expression<Func<T, bool>>? filtre, Expression<Func<T, object?>>[] includes)
        {
            IQueryable<T> sorgu = _set;

            foreach (var include in includes)
            {
                sorgu = sorgu.Include(include);
            }

            if (filtre != null)
            {
                sorgu = sorgu.Where(filtre);
            }

            return sorgu;
        }

        public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] includes)
        {
            return await Sorgu(filtre, includes).ToListAsync();
        }

        // Belirtilen alana göre azalan sıralayıp ilk "adet" kaydı getirir (son işlemler, son dosyalar vb.)
        public async Task<List<T>> GetSonAsync<TKey>(Expression<Func<T, TKey>> siralama, int adet, Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] includes)
        {
            return await Sorgu(filtre, includes)
                .OrderByDescending(siralama)
                .Take(adet)
                .ToListAsync();
        }

        public async Task<T?> GetAsync(Expression<Func<T, bool>> filtre, params Expression<Func<T, object?>>[] includes)
        {
            return await Sorgu(filtre, includes).FirstOrDefaultAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _set.FindAsync(id);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? filtre = null)
        {
            if (filtre == null)
            {
                return await _set.CountAsync();
            }
            return await _set.CountAsync(filtre);
        }

        public async Task<long> SumAsync(Expression<Func<T, long>> secici, Expression<Func<T, bool>>? filtre = null)
        {
            if (filtre == null)
            {
                return await _set.SumAsync(secici);
            }
            return await _set.Where(filtre).SumAsync(secici);
        }

        // Ekle / güncelle / sil sadece değişikliği işaretler; veritabanına yazma SaveAsync ile olur
        public async Task AddAsync(T entity)
        {
            await _set.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _set.Update(entity);
        }

        public void Delete(T entity)
        {
            _set.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
