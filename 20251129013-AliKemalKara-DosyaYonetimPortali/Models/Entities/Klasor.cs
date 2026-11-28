using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    public class Klasor
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Ad { get; set; } = "";

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public int? UstKlasorId { get; set; }
        public Klasor? UstKlasor { get; set; }
        public ICollection<Klasor> AltKlasorler { get; set; } = new List<Klasor>();

        public int KullaniciId { get; set; }
        public Kullanici? Kullanici { get; set; }

        public ICollection<Dosya> Dosyalar { get; set; } = new List<Dosya>();
    }
}
