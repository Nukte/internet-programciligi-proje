using System.Linq.Expressions;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] includes);
        Task<List<T>> GetSonAsync<TKey>(Expression<Func<T, TKey>> siralama, int adet, Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] includes);
        Task<T?> GetAsync(Expression<Func<T, bool>> filtre, params Expression<Func<T, object?>>[] includes);
        Task<T?> GetByIdAsync(int id);
        Task<int> CountAsync(Expression<Func<T, bool>>? filtre = null);
        Task<long> SumAsync(Expression<Func<T, long>> secici, Expression<Func<T, bool>>? filtre = null);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveAsync();
    }
}
