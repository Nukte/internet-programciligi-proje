using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels
{
    // Giriş (Login) formunun modeli. Formdan gelen bilgiler bu sınıfa doldurulur.
    // [Required], [EmailAddress] gibi attribute'lar form doğrulamasını (validation) sağlar.
    public class GirisVM
    {
        // Giriş yapılacak e-posta adresi (zorunlu, geçerli e-posta biçiminde olmalı)
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        // Kullanıcının yazdığı şifre (zorunlu, ekranda gizli gösterilir)
        [Required(ErrorMessage = "Şifre zorunludur."), DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = "";

        // İşaretlenirse tarayıcı kapansa bile oturum açık kalır (kalıcı cookie)
        [Display(Name = "Beni hatırla")]
        public bool BeniHatirla { get; set; }

        // Girişten sonra dönülecek sayfanın adresi (giriş gerektiren bir sayfadan gelindiyse)
        public string? ReturnUrl { get; set; }
    }

    // Kayıt (Register) formunun modeli. Yeni üye olurken doldurulan alanlar.
    public class KayitVM
    {
        // Yeni kullanıcının adı soyadı (zorunlu, en fazla 100 karakter)
        [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        // Yeni kullanıcının e-posta adresi (zorunlu, geçerli biçimde, en fazla 150 karakter)
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin."), StringLength(150)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        // Belirlenen şifre (zorunlu, 6-50 karakter arası)
        [Required(ErrorMessage = "Şifre zorunludur."), StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır."), DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = "";

        // Şifrenin tekrarı; [Compare] ile Sifre alanıyla aynı olup olmadığı kontrol edilir
        [Compare(nameof(Sifre), ErrorMessage = "Şifreler eşleşmiyor."), DataType(DataType.Password)]
        [Display(Name = "Şifre (Tekrar)")]
        public string SifreTekrar { get; set; } = "";
    }
}
