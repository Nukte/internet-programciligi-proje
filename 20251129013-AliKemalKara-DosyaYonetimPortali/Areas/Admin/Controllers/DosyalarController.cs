using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    // Admin panelindeki "Dosyalar" sayfası (/Admin/Dosyalar).
    // Yönetici tüm kullanıcıların dosyalarını listeler, filtreler ve kalıcı olarak silebilir.
    public class DosyalarController : AdminBaseController
    {
        private readonly IRepository<Dosya> _dosyalar;
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<IslemLog> _loglar;
        // Sunucudaki klasör yollarını bulmak için (dosyayı diskten silerken kullanılır)
        private readonly IWebHostEnvironment _env;

        // Bağımlılıklar Dependency Injection ile otomatik gelir
        public DosyalarController(IRepository<Dosya> dosyalar, IRepository<Kullanici> kullanicilar,
            IRepository<IslemLog> loglar, IWebHostEnvironment env)
        {
            _dosyalar = dosyalar;
            _kullanicilar = kullanicilar;
            _loglar = loglar;
            _env = env;
        }

        // GET /Admin/Dosyalar
        // Tüm dosyaları listeler. Filtreler:
        //   q           → dosya adında aranacak metin
        //   kullaniciId → sadece bu kullanıcının dosyaları
        //   durum       → "aktif" (varsayılan), "cop" (çöptekiler) veya "hepsi"
        public async Task<IActionResult> Index(string? q, int? kullaniciId, string durum = "aktif")
        {
            // Arama metninin başındaki/sonundaki boşlukları at (q boşsa null kalır)
            if (q != null)
            {
                q = q.Trim();
            }

            // 1) Tüm dosyaları sahibi (Kullanici) ve klasörü (Klasor) ile birlikte çek
            // Not: filtreler bellekte uygulanıyor; dosya sayısı çok artarsa veritabanı sorgusuna taşınmalı
            var liste = await _dosyalar.GetAllAsync(null, d => d.Kullanici, d => d.Klasor);

            // 2) Arama metni varsa: adında bu metin geçen dosyalar (büyük/küçük harf fark etmez)
            if (!string.IsNullOrEmpty(q))
            {
                liste = liste.Where(d => d.OrijinalAd.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // 3) Kullanıcı seçildiyse: sadece o kullanıcının dosyaları
            if (kullaniciId != null)
            {
                liste = liste.Where(d => d.KullaniciId == kullaniciId).ToList();
            }

            // 4) Duruma göre filtre ("hepsi" seçiliyse filtre uygulanmaz)
            if (durum == "aktif")
            {
                liste = liste.Where(d => !d.SilindiMi).ToList();
            }
            else if (durum == "cop")
            {
                liste = liste.Where(d => d.SilindiMi).ToList();
            }

            // 5) Filtre kutularının seçili değerlerini ve kullanıcı açılır listesini View'a gönder
            ViewBag.Q = q;
            ViewBag.KullaniciId = kullaniciId;
            ViewBag.Durum = durum;
            ViewBag.Kullanicilar = (await _kullanicilar.GetAllAsync()).OrderBy(k => k.AdSoyad).ToList();

            // 6) En yeni yüklenen en üstte olacak şekilde sırala ve sayfayı döndür
            return View(liste.OrderByDescending(d => d.YuklenmeTarihi).ToList());
        }

        // POST /Admin/Dosyalar/Sil (AJAX ile çağrılır)
        // Dosyayı veritabanından ve diskten kalıcı olarak siler. JSON { basarili, mesaj } döndürür.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            // 1) Dosyayı bul; yoksa hata mesajı dön
            var dosya = await _dosyalar.GetByIdAsync(id);
            if (dosya == null)
            {
                return Json(new { basarili = false, mesaj = "Dosya bulunamadı." });
            }

            // 2) Veritabanından sil ve işlem kaydı (log) ekle, sonra kaydet
            _dosyalar.Delete(dosya);
            await _loglar.LogEkle(User.KullaniciId(), "Admin Dosya Silme", $"'{dosya.OrijinalAd}' dosyası yönetici tarafından silindi.");
            await _dosyalar.SaveAsync();

            // 3) Fiziksel dosyayı da sunucu diskinden sil
            _env.DiskSil(dosya.KayitliAd);
            return Json(new { basarili = true, mesaj = "Dosya kalıcı olarak silindi." });
        }
    }
}
