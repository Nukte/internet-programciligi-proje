using System.ComponentModel.DataAnnotations;

namespace FilePortal.ViewModels
{
    public class LoginModel
    {
        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        public string UserName { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Beni Hatırla")]
        public bool KeepMe { get; set; }

        // Giriş sayfasına yönlendirilmeden önce açılmak istenen adres
        public string? ReturnUrl { get; set; }
    }
}
