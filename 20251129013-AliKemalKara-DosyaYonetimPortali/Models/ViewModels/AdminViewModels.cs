using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels
{
    public class DashboardVM
    {
        public int KullaniciSayisi { get; set; }
        public int AktifKullaniciSayisi { get; set; }
        public int DosyaSayisi { get; set; }
        public int CoptekiDosyaSayisi { get; set; }
        public int KlasorSayisi { get; set; }
        public int AktifPaylasimSayisi { get; set; }
        public long ToplamBoyut { get; set; }
        public List<Dosya> SonDosyalar { get; set; } = new();
        public List<IslemLog> SonIslemler { get; set; } = new();
    }

    public class KullaniciFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin."), StringLength(150)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        // Yeni kullanıcıda zorunlu, düzenlemede boş bırakılırsa şifre değişmez
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır."), DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string? Sifre { get; set; }

        [Required, Display(Name = "Rol")]
        public string Rol { get; set; } = Roller.Uye;

        [Range(1, 100000, ErrorMessage = "Kota 1 ile 100000 MB arasında olmalıdır.")]
        [Display(Name = "Depolama Kotası (MB)")]
        public int KotaMB { get; set; } = 500;

        [Display(Name = "Aktif")]
        public bool AktifMi { get; set; } = true;
    }

    public class KullaniciListeVM
    {
        public Kullanici Kullanici { get; set; } = null!;
        public int DosyaSayisi { get; set; }
        public long KullanilanByte { get; set; }
    }
}
