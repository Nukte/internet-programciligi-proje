using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    // Veritabanındaki "Dosyalar" tablosunun karşılığı (entity).
    // Kullanıcının yüklediği her dosyanın bilgisi burada tutulur; dosyanın kendisi sunucu diskinde durur.
    public class Dosya
    {
        // Birincil anahtar (Primary Key)
        public int Id { get; set; }

        // Kullanıcının yüklerken verdiği asıl dosya adı (örn: "rapor.pdf"), ekranda bu gösterilir
        [Required, StringLength(255)]
        public string OrijinalAd { get; set; } = "";

        // Diskte saklanan benzersiz ad (Guid + uzantı). Aynı adlı iki dosya çakışmasın diye kullanılır.
        [Required, StringLength(100)]
        public string KayitliAd { get; set; } = "";

        // Dosya uzantısı (örn: ".pdf")
        [StringLength(20)]
        public string Uzanti { get; set; } = "";

        // Dosyanın türü (MIME tipi, örn: "image/png"). İndirirken tarayıcıya bu bildirilir.
        [StringLength(150)]
        public string IcerikTipi { get; set; } = "application/octet-stream";

        // Dosyanın boyutu, byte cinsinden (kota hesabında kullanılır)
        public long BoyutByte { get; set; }

        // Dosyanın yüklendiği tarih
        public DateTime YuklenmeTarihi { get; set; } = DateTime.Now;

        // Çöp kutusu (soft delete): true ise dosya çöpe atılmış demektir, gerçekte silinmemiştir
        public bool SilindiMi { get; set; }

        // Çöpe atıldığı tarih (çöpte değilse null)
        public DateTime? SilinmeTarihi { get; set; }

        // Dosyanın bulunduğu klasörün Id'si (yabancı anahtar). null ise dosya kök dizindedir.
        public int? KlasorId { get; set; }

        // İlişki: dosyanın bulunduğu klasör
        public Klasor? Klasor { get; set; }

        // Dosyanın sahibi olan kullanıcının Id'si (yabancı anahtar)
        public int KullaniciId { get; set; }

        // İlişki: dosyanın sahibi olan kullanıcı
        public Kullanici? Kullanici { get; set; }

        // İlişki (bire-çok): bu dosya için oluşturulan paylaşım linkleri
        public ICollection<Paylasim> Paylasimlar { get; set; } = new List<Paylasim>();
    }
}
