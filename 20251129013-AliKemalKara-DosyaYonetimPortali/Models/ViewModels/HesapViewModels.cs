using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels
{
    public class GirisVM
    {
        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Şifre zorunludur."), DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = "";

        [Display(Name = "Beni hatırla")]
        public bool BeniHatirla { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class KayitVM
    {
        [Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        [Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta girin."), StringLength(150)]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Şifre zorunludur."), StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır."), DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Sifre { get; set; } = "";

        [Compare(nameof(Sifre), ErrorMessage = "Şifreler eşleşmiyor."), DataType(DataType.Password)]
        [Display(Name = "Şifre (Tekrar)")]
        public string SifreTekrar { get; set; } = "";
    }
}
