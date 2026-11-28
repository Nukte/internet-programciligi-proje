using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    public class IslemLog
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Islem { get; set; } = "";

        [StringLength(500)]
        public string Aciklama { get; set; } = "";

        public DateTime Tarih { get; set; } = DateTime.Now;

        public int? KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }
    }
}
