using System.ComponentModel.DataAnnotations;

namespace FilePortal.ViewModels
{
    public class RoleModel
    {
        public string? Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol Adı Giriniz!")]
        [StringLength(50)]
        public string Name { get; set; }

        // Listede gösterilir: bu rolde kaç kullanıcı var
        public int UserCount { get; set; }
    }
}
