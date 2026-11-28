using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    public class Paylasim
    {
        public int Id { get; set; }

        [Required, StringLength(32)]
        public string Token { get; set; } = Guid.NewGuid().ToString("N");

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime? BitisTarihi { get; set; }
        public int IndirmeSayisi { get; set; }
        public bool AktifMi { get; set; } = true;

        public int DosyaId { get; set; }
        public Dosya? Dosya { get; set; }
    }
}
