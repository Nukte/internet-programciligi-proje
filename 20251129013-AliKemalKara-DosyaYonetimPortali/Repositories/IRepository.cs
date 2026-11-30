using System.Linq.Expressions;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories
{
    // Genel (generic) veri erişim arayüzü: her tablo (Dosya, Klasor, Kullanici...) için aynı metotları sunar.
    // Controller'lar veritabanına doğrudan değil, bu arayüz üzerinden erişir.
    public interface IRepository<T> where T : class
    {
        // Filtreye uyan tüm kayıtları liste olarak getirir. Filtre verilmezse tablonun tamamı gelir.
        // "includes" ile ilişkili tablolar da yüklenebilir (örn. paylaşımla birlikte dosyası).
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] includes);

        // Kayıtları verilen alana göre büyükten küçüğe sıralar ve ilk "adet" kadarını getirir (örn. son 5 işlem).
        Task<List<T>> GetSonAsync<TKey>(Expression<Func<T, TKey>> siralama, int adet, Expression<Func<T, bool>>? filtre = null, params Expression<Func<T, object?>>[] includes);

        // Filtreye uyan ilk kaydı getirir; bulunamazsa null döner.
        Task<T?> GetAsync(Expression<Func<T, bool>> filtre, params Expression<Func<T, object?>>[] includes);

        // Birincil anahtara (Id) göre tek kayıt getirir; bulunamazsa null döner.
        Task<T?> GetByIdAsync(int id);

        // Filtreye uyan kayıt sayısını döndürür. Filtre yoksa tablodaki toplam kayıt sayısı.
        Task<int> CountAsync(Expression<Func<T, bool>>? filtre = null);

        // Seçilen sayısal alanın toplamını döndürür (örn. kullanıcının dosyalarının toplam boyutu).
        Task<long> SumAsync(Expression<Func<T, long>> secici, Expression<Func<T, bool>>? filtre = null);

        // Yeni kaydı eklenecek olarak işaretler (veritabanına SaveAsync ile yazılır).
        Task AddAsync(T entity);

        // Kaydı güncellenecek olarak işaretler (veritabanına SaveAsync ile yazılır).
        void Update(T entity);

        // Kaydı silinecek olarak işaretler (veritabanına SaveAsync ile yazılır).
        void Delete(T entity);

        // Bekleyen tüm ekleme/güncelleme/silme işlemlerini veritabanına kaydeder.
        Task SaveAsync();
    }
}
