using System.ComponentModel.DataAnnotations;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities
{
    // Veritabanındaki "Paylasimlar" tablosunun karşılığı (entity).
    // Bir dosya için oluşturulan paylaşım linkidir; linki bilen herkes dosyayı indirebilir.
    public class Paylasim
    {
        // Birincil anahtar (Primary Key)
        public int Id { get; set; }

        // Linkteki rastgele, tahmin edilemez kod (32 karakterlik Guid). Paylaşım adresi bununla bulunur.
        [Required, StringLength(32)]
        public string Token { get; set; } = Guid.NewGuid().ToString("N");

        // Paylaşımın oluşturulduğu tarih
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Linkin geçerlilik bitiş tarihi (null ise süresiz)
        public DateTime? BitisTarihi { get; set; }

        // Bu link üzerinden dosyanın kaç kez indirildiği
        public int IndirmeSayisi { get; set; }

        // Link aktif mi? false ise link iptal edilmiştir, indirme yapılamaz
        public bool AktifMi { get; set; } = true;

        // Paylaşılan dosyanın Id'si (yabancı anahtar)
        public int DosyaId { get; set; }

        // İlişki: paylaşılan dosya
        public Dosya? Dosya { get; set; }
    }
}
