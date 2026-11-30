using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    // Veritabanındaki "IslemLoglari" tablosunun karşılığı (entity).
    // Sistemde yapılan her önemli işlemin (giriş, yükleme, silme, paylaşım...) kaydı tutulur.
    public class IslemLog
    {
        // Birincil anahtar (Primary Key)
        public int Id { get; set; }

        // İşlemin kısa adı (örn: "Giriş", "Dosya Yükleme")
        [Required, StringLength(50)]
        public string Islem { get; set; } = "";

        // İşlemin ayrıntılı açıklaması (örn: "'rapor.pdf' dosyası yüklendi.")
        [StringLength(500)]
        public string Aciklama { get; set; } = "";

        // İşlemin yapıldığı tarih ve saat
        public DateTime Tarih { get; set; } = DateTime.Now;

        // İşlemi yapan kullanıcının Id'si (yabancı anahtar). null olabilir (örn: giriş yapmamış biri).
        public int? KullaniciId { get; set; }

        // İlişki: işlemi yapan kullanıcı
        public Kullanici? Kullanici { get; set; }
    }
}
