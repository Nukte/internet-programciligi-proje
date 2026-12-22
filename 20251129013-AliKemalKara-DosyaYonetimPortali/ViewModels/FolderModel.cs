using System.ComponentModel.DataAnnotations;

namespace FilePortal.ViewModels
{
    public class FolderModel : BaseModel
    {
        [Display(Name = "Klasör Adı")]
        [Required(ErrorMessage = "Klasör Adı Giriniz!")]
        [StringLength(100)]
        public string Name { get; set; }

        public int? ParentFolderId { get; set; }
    }
}
