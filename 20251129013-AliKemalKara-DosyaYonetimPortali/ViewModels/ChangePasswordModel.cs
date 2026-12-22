using System.ComponentModel.DataAnnotations;

namespace FilePortal.ViewModels
{
    public class ChangePasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut Parolayı Giriniz!")]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni Parolayı Giriniz!")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [Display(Name = "Yeni Parola Tekrar")]
        [Required(ErrorMessage = "Yeni Parolayı Tekrar Giriniz!")]
        [Compare("NewPassword", ErrorMessage = "Parolalar eşleşmiyor!")]
        [DataType(DataType.Password)]
        public string NewPasswordConfirm { get; set; }
    }
}
