using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    // Sistemdeki rol adları. Yazım hatası olmasın diye sabit (const) olarak tek yerde tutulur.
    // Örn: [Authorize(Roles = Roller.Admin)]
    public static class Roller
    {
        // Yönetici rolü: Admin paneline girebilir
        public const string Admin = "Admin";
        // Normal üye rolü: sadece kendi dosyalarını yönetir
        public const string Uye = "Uye";
    }

    // Veritabanındaki "Kullanicilar" tablosunun karşılığı (entity).
    // Siteye kayıt olan her kişi bir Kullanici satırıdır.
    public class Kullanici
    {
        // Birincil anahtar (Primary Key), veritabanı otomatik artırır
        public int Id { get; set; }

        // Kullanıcının adı ve soyadı (zorunlu, en fazla 100 karakter)
        [Required, StringLength(100)]
        public string AdSoyad { get; set; } = "";

        // Giriş için kullanılan e-posta adresi (zorunlu, en fazla 150 karakter)
        [Required, StringLength(150)]
        public string Email { get; set; } = "";

        // Şifrenin kendisi değil, hash'lenmiş (şifrelenmiş) hali saklanır
        [Required]
        public string SifreHash { get; set; } = "";

        // Kullanıcının rolü: "Admin" veya "Uye" (varsayılan: Uye)
        [Required, StringLength(20)]
        public string Rol { get; set; } = Roller.Uye;

        // Kullanıcının yükleyebileceği toplam dosya boyutu sınırı, MB cinsinden (varsayılan 500 MB)
        public int KotaMB { get; set; } = 500;

        // Hesap aktif mi? false ise kullanıcı giriş yapamaz (admin pasif yapabilir)
        public bool AktifMi { get; set; } = true;

        // Hesabın oluşturulduğu tarih
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // İlişki (bire-çok): bir kullanıcının birden çok klasörü olabilir
        public ICollection<Klasor> Klasorler { get; set; } = new List<Klasor>();

        // İlişki (bire-çok): bir kullanıcının birden çok dosyası olabilir
        public ICollection<Dosya> Dosyalar { get; set; } = new List<Dosya>();
    }
}
