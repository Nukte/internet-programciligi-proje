using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    public static class Roller
    {
        public const string Admin = "Admin";
        public const string Uye = "Uye";
    }

    public class Kullanici
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string AdSoyad { get; set; } = "";

        [Required, StringLength(150)]
        public string Email { get; set; } = "";

        [Required]
        public string SifreHash { get; set; } = "";

        [Required, StringLength(20)]
        public string Rol { get; set; } = Roller.Uye;

        public int KotaMB { get; set; } = 500;
        public bool AktifMi { get; set; } = true;
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        public ICollection<Klasor> Klasorler { get; set; } = new List<Klasor>();
        public ICollection<Dosya> Dosyalar { get; set; } = new List<Dosya>();
    }
}
