using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    public class Dosya
    {
        public int Id { get; set; }

        [Required, StringLength(255)]
        public string OrijinalAd { get; set; } = "";

        // Diskte saklanan benzersiz ad (Guid + uzantı)
        [Required, StringLength(100)]
        public string KayitliAd { get; set; } = "";

        [StringLength(20)]
        public string Uzanti { get; set; } = "";

        [StringLength(150)]
        public string IcerikTipi { get; set; } = "application/octet-stream";

        public long BoyutByte { get; set; }
        public DateTime YuklenmeTarihi { get; set; } = DateTime.Now;

        // Çöp kutusu (soft delete)
        public bool SilindiMi { get; set; }
        public DateTime? SilinmeTarihi { get; set; }

        public int? KlasorId { get; set; }
        public Klasor? Klasor { get; set; }

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public ICollection<Paylasim> Paylasimlar { get; set; } = new List<Paylasim>();
    }
}
