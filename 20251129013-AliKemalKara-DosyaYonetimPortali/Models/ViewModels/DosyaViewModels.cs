using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels
{
    public class DosyalarimVM
    {
        public Klasor? AktifKlasor { get; set; }
        public List<Klasor> Yol { get; set; } = new();          // breadcrumb: kökten aktif klasöre
        public List<Klasor> AltKlasorler { get; set; } = new();
        public List<Dosya> Dosyalar { get; set; } = new();
        public long KullanilanByte { get; set; }
        public int KotaMB { get; set; }

        public double KotaYuzde => Math.Min(100, KullanilanByte * 100.0 / (KotaMB * 1024L * 1024));
    }
}
