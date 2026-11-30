using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels
{
    // Admin paneli ana sayfasında (Dashboard) gösterilen özet bilgilerin modeli.
    // DashboardController.Index bu sınıfı doldurup View'a gönderir.
    public class DashboardVM
    {
        // Sistemdeki toplam kullanıcı sayısı
        public int KullaniciSayisi { get; set; }
        // Hesabı aktif olan kullanıcı sayısı
        public int AktifKullaniciSayisi { get; set; }
        // Çöpte olmayan dosya sayısı
        public int DosyaSayisi { get; set; }
        // Çöp kutusundaki dosya sayısı
        public int CoptekiDosyaSayisi { get; set; }
        // Toplam klasör sayısı
        public int KlasorSayisi { get; set; }
        // Aktif (iptal edilmemiş) paylaşım linki sayısı
        public int AktifPaylasimSayisi { get; set; }
        // Tüm dosyaların toplam boyutu (byte)
        public long ToplamBoyut { get; set; }
        // Son yüklenen dosyalar listesi
        public List<Dosya> SonDosyalar { get; set; } = new();
        // Son yapılan işlemler (log kayıtları) listesi
        public List<IslemLog> SonIslemler { get; set; } = new();
    }

    // Admin panelinde kullanıcı ekleme / düzenleme formunun modeli.
    public class KullaniciFormVM
    {
        // Düzenlenen kullanıcının Id'si (yeni kullanıcı eklerken 0 olur)
        public int Id { get; set; }

        // Kullanıcının adı soyadı (zorunlu, en fazla 100 karakter)
        [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        // Kullanıcının e-posta adresi (zorunlu, geçerli biçimde, en fazla 150 karakter)
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin."), StringLength(150)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        // Yeni kullanıcıda zorunlu, düzenlemede boş bırakılırsa şifre değişmez
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır."), DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string? Sifre { get; set; }

        // Kullanıcının rolü: "Admin" veya "Uye"
        [Required, Display(Name = "Rol")]
        public string Rol { get; set; } = Roller.Uye;

        // Depolama kotası, MB cinsinden (1 ile 100000 arası)
        [Range(1, 100000, ErrorMessage = "Kota 1 ile 100000 MB arasında olmalıdır.")]
        [Display(Name = "Depolama Kotası (MB)")]
        public int KotaMB { get; set; } = 500;

        // Hesap aktif mi? (işaret kaldırılırsa kullanıcı giriş yapamaz)
        [Display(Name = "Aktif")]
        public bool AktifMi { get; set; } = true;
    }

    // Admin panelindeki kullanıcı listesinin bir satırı:
    // kullanıcının kendisi + kaç dosyası olduğu + ne kadar yer kullandığı.
    public class KullaniciListeVM
    {
        // Satırdaki kullanıcı (null! → her zaman dolu geleceğini derleyiciye söyler)
        public Kullanici Kullanici { get; set; } = null!;
        // Kullanıcının dosya sayısı
        public int DosyaSayisi { get; set; }
        // Kullanıcının dosyalarının toplam boyutu (byte)
        public long KullanilanByte { get; set; }
    }
}
