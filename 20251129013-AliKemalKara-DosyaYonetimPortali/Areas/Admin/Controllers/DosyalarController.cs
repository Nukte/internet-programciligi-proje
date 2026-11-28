using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    public class DosyalarController : AdminBaseController
    {
        private readonly IRepository<Dosya> _dosyalar;
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<IslemLog> _loglar;
        private readonly IWebHostEnvironment _env;

        public DosyalarController(IRepository<Dosya> dosyalar, IRepository<Kullanici> kullanicilar,
            IRepository<IslemLog> loglar, IWebHostEnvironment env)
        {
            _dosyalar = dosyalar;
            _kullanicilar = kullanicilar;
            _loglar = loglar;
            _env = env;
        }

        // durum: "aktif" (varsayılan), "cop" veya "hepsi"
        public async Task<IActionResult> Index(string? q, int? kullaniciId, string durum = "aktif")
        {
            q = q?.Trim();

            // Not: filtreler bellekte uygulanıyor; dosya sayısı çok artarsa veritabanı sorgusuna taşınmalı
            var liste = await _dosyalar.GetAllAsync(null, d => d.Kullanici, d => d.Klasor);

            if (!string.IsNullOrEmpty(q))
            {
                liste = liste.Where(d => d.OrijinalAd.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (kullaniciId != null)
            {
                liste = liste.Where(d => d.KullaniciId == kullaniciId).ToList();
            }

            if (durum == "aktif")
            {
                liste = liste.Where(d => !d.SilindiMi).ToList();
            }
            else if (durum == "cop")
            {
                liste = liste.Where(d => d.SilindiMi).ToList();
            }

            ViewBag.Q = q;
            ViewBag.KullaniciId = kullaniciId;
            ViewBag.Durum = durum;
            ViewBag.Kullanicilar = (await _kullanicilar.GetAllAsync()).OrderBy(k => k.AdSoyad).ToList();
            return View(liste.OrderByDescending(d => d.YuklenmeTarihi).ToList());
        }

        // AJAX: dosyayı veritabanından ve diskten kalıcı olarak siler
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var dosya = await _dosyalar.GetByIdAsync(id);
            if (dosya == null) return Json(new { basarili = false, mesaj = "Dosya bulunamadı." });

            _dosyalar.Delete(dosya);
            await _loglar.LogEkle(User.KullaniciId(), "Admin Dosya Silme", $"'{dosya.OrijinalAd}' dosyası yönetici tarafından silindi.");
            await _dosyalar.SaveAsync();
            _env.DiskSil(dosya.KayitliAd);
            return Json(new { basarili = true, mesaj = "Dosya kalıcı olarak silindi." });
        }
    }
}
