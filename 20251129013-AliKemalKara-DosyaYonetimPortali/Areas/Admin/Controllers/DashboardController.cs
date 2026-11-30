using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    // Admin panelinin ana sayfası (/Admin/Dashboard).
    // Sistemdeki kullanıcı, dosya, klasör, paylaşım sayılarını ve son hareketleri özet olarak gösterir.
    public class DashboardController : AdminBaseController
    {
        // Her tablo için generic repository (veritabanı işlemleri bunların üzerinden yapılır)
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<Dosya> _dosyalar;
        private readonly IRepository<Klasor> _klasorler;
        private readonly IRepository<Paylasim> _paylasimlar;
        private readonly IRepository<IslemLog> _loglar;

        // Repository'ler Program.cs'teki kayıtlardan Dependency Injection ile otomatik gelir
        public DashboardController(IRepository<Kullanici> kullanicilar, IRepository<Dosya> dosyalar,
            IRepository<Klasor> klasorler, IRepository<Paylasim> paylasimlar, IRepository<IslemLog> loglar)
        {
            _kullanicilar = kullanicilar;
            _dosyalar = dosyalar;
            _klasorler = klasorler;
            _paylasimlar = paylasimlar;
            _loglar = loglar;
        }

        // GET /Admin/Dashboard
        // İstatistikleri toplayıp DashboardVM modeline doldurur ve özet sayfasını döndürür.
        public async Task<IActionResult> Index()
        {
            var vm = new DashboardVM
            {
                // 1) Kullanıcı sayıları (toplam ve aktif olanlar)
                KullaniciSayisi = await _kullanicilar.CountAsync(),
                AktifKullaniciSayisi = await _kullanicilar.CountAsync(k => k.AktifMi),

                // 2) Dosya sayıları: çöpte olmayanlar ve çöptekiler ayrı sayılır
                DosyaSayisi = await _dosyalar.CountAsync(d => !d.SilindiMi),
                CoptekiDosyaSayisi = await _dosyalar.CountAsync(d => d.SilindiMi),

                // 3) Klasör ve aktif paylaşım sayıları
                KlasorSayisi = await _klasorler.CountAsync(),
                AktifPaylasimSayisi = await _paylasimlar.CountAsync(p => p.AktifMi),

                // 4) Tüm dosyaların toplam boyutu (byte cinsinden)
                ToplamBoyut = await _dosyalar.SumAsync(d => d.BoyutByte),

                // 5) Son yüklenen 5 dosya ve son 8 işlem kaydı (sahibi olan kullanıcı bilgisiyle birlikte)
                SonDosyalar = await _dosyalar.GetSonAsync(d => d.YuklenmeTarihi, 5, null, d => d.Kullanici),
                SonIslemler = await _loglar.GetSonAsync(l => l.Tarih, 8, null, l => l.Kullanici)
            };
            return View(vm);
        }
    }
}
