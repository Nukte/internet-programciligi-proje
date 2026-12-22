using System.ComponentModel.DataAnnotations;

namespace FilePortal.ViewModels
{
    // Admin panelinde kullanıcı listesi ve kullanıcı ekleme/düzenleme formu.
    // Identity'de kullanıcı Id'si string olduğu için BaseModel'den türemiyor.
    public class UserModel
    {
        public string? Id { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        [StringLength(50)]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz!")]
        public string Email { get; set; }

        // Eklemede zorunlu, düzenlemede boş bırakılırsa parola değişmez
        [Display(Name = "Parola")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Display(Name = "Kota (MB)")]
        [Range(1, 100000, ErrorMessage = "Kota 1 ile 100000 MB arasında olmalıdır!")]
        public int QuotaMB { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        public DateTime Created { get; set; }
        public string? PhotoUrl { get; set; }

        // Sadece listede gösterilen bilgiler
        public string? Roles { get; set; }
        public int FileCount { get; set; }
        public long UsedSize { get; set; }
    }
}
