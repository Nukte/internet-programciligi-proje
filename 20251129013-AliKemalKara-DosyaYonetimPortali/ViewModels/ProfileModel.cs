using System.ComponentModel.DataAnnotations;

namespace FilePortal.ViewModels
{
    // Kullanıcının kendi profilini düzenlediği form
    public class ProfileModel
    {
        [Display(Name = "Kullanıcı Adı")]
        public string? UserName { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; }

        public string? PhotoUrl { get; set; }

        [Display(Name = "Yeni Fotoğraf")]
        public IFormFile? PhotoFile { get; set; }
    }
}
