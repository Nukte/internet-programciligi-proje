using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels
{
    // "Dosyalarım" sayfasının modeli: açık olan klasör, içindeki alt klasörler ve dosyalar,
    // üstteki klasör yolu (breadcrumb) ve kota kullanım bilgisi.
    public class DosyalarimVM
    {
        // Şu an açık olan klasör (null ise kök dizindeyiz)
        public Klasor? AktifKlasor { get; set; }

        // Breadcrumb: kökten aktif klasöre kadar olan klasörler sırasıyla (Ana > Okul > Ödevler gibi)
        public List<Klasor> Yol { get; set; } = new();

        // Açık klasörün içindeki alt klasörler
        public List<Klasor> AltKlasorler { get; set; } = new();

        // Açık klasörün içindeki dosyalar
        public List<Dosya> Dosyalar { get; set; } = new();

        // Kullanıcının şu ana kadar kullandığı toplam alan (byte)
        public long KullanilanByte { get; set; }

        // Kullanıcının kotası (MB)
        public int KotaMB { get; set; }

        // Kotanın yüzde kaçı dolu? (ilerleme çubuğu için, en fazla 100)
        public double KotaYuzde
        {
            get
            {
                // Kotayı MB'tan byte'a çevir (1 MB = 1024 * 1024 byte)
                long kotaByte = KotaMB * 1024L * 1024;
                double yuzde = KullanilanByte * 100.0 / kotaByte;
                // Kota aşılmışsa bile çubuk %100'ü geçmesin
                return Math.Min(100, yuzde);
            }
        }
    }
}
