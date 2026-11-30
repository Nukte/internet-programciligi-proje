using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    // Veritabanındaki "Klasorler" tablosunun karşılığı (entity).
    // Kullanıcının dosyalarını gruplamak için oluşturduğu klasör. Klasörler iç içe olabilir.
    public class Klasor
    {
        // Birincil anahtar (Primary Key)
        public int Id { get; set; }

        // Klasörün adı (zorunlu, en fazla 100 karakter)
        [Required, StringLength(100)]
        public string Ad { get; set; } = "";

        // Klasörün oluşturulduğu tarih
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Üst klasörün Id'si (yabancı anahtar). null ise bu klasör en üst seviyededir (kök).
        public int? UstKlasorId { get; set; }

        // İlişki: bu klasörün içinde bulunduğu üst klasör
        public Klasor? UstKlasor { get; set; }

        // İlişki (bire-çok, kendine): bu klasörün içindeki alt klasörler
        public ICollection<Klasor> AltKlasorler { get; set; } = new List<Klasor>();

        // Klasörün sahibi olan kullanıcının Id'si (yabancı anahtar)
        public int KullaniciId { get; set; }

        // İlişki: klasörün sahibi olan kullanıcı
        public Kullanici? Kullanici { get; set; }

        // İlişki (bire-çok): bu klasörün içindeki dosyalar
        public ICollection<Dosya> Dosyalar { get; set; } = new List<Dosya>();
    }
}
