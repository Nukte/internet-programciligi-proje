using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<Dosya> _dosyalar;
        private readonly IRepository<Klasor> _klasorler;
        private readonly IRepository<Paylasim> _paylasimlar;
        private readonly IRepository<IslemLog> _loglar;

        public DashboardController(IRepository<Kullanici> kullanicilar, IRepository<Dosya> dosyalar,
            IRepository<Klasor> klasorler, IRepository<Paylasim> paylasimlar, IRepository<IslemLog> loglar)
        {
            _kullanicilar = kullanicilar;
            _dosyalar = dosyalar;
            _klasorler = klasorler;
            _paylasimlar = paylasimlar;
            _loglar = loglar;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardVM
            {
                KullaniciSayisi = await _kullanicilar.CountAsync(),
                AktifKullaniciSayisi = await _kullanicilar.CountAsync(k => k.AktifMi),
                DosyaSayisi = await _dosyalar.CountAsync(d => !d.SilindiMi),
                CoptekiDosyaSayisi = await _dosyalar.CountAsync(d => d.SilindiMi),
                KlasorSayisi = await _klasorler.CountAsync(),
                AktifPaylasimSayisi = await _paylasimlar.CountAsync(p => p.AktifMi),
                ToplamBoyut = await _dosyalar.SumAsync(d => d.BoyutByte),
                SonDosyalar = await _dosyalar.GetSonAsync(d => d.YuklenmeTarihi, 5, null, d => d.Kullanici),
                SonIslemler = await _loglar.GetSonAsync(l => l.Tarih, 8, null, l => l.Kullanici)
            };
            return View(vm);
        }
    }
}
