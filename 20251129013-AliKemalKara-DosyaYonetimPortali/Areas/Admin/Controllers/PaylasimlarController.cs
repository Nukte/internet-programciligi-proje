using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    // Admin panelindeki "Paylaşımlar" sayfası (/Admin/Paylasimlar).
    // Yönetici tüm paylaşım linklerini görür, iptal edip yeniden açabilir veya silebilir.
    public class PaylasimlarController : AdminBaseController
    {
        private readonly IRepository<Paylasim> _paylasimlar;
        private readonly IRepository<IslemLog> _loglar;

        // Repository'ler Dependency Injection ile otomatik gelir
        public PaylasimlarController(IRepository<Paylasim> paylasimlar, IRepository<IslemLog> loglar)
        {
            _paylasimlar = paylasimlar;
            _loglar = loglar;
        }

        // GET /Admin/Paylasimlar
        // Tüm paylaşımları, paylaşılan dosya ve dosyanın sahibi ile birlikte listeler (en yeni en üstte).
        public async Task<IActionResult> Index()
        {
            var liste = await _paylasimlar.GetAllAsync(null, p => p.Dosya!.Kullanici);
            return View(liste.OrderByDescending(p => p.OlusturmaTarihi).ToList());
        }

        // POST /Admin/Paylasimlar/DurumDegistir (AJAX ile çağrılır)
        // Paylaşım linkini aktifse iptal eder, iptalse yeniden açar. JSON { basarili, aktifMi, mesaj } döndürür.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumDegistir(int id)
        {
            // 1) Paylaşımı bul; yoksa hata mesajı dön
            var paylasim = await _paylasimlar.GetByIdAsync(id);
            if (paylasim == null)
            {
                return Json(new { basarili = false, mesaj = "Paylaşım bulunamadı." });
            }

            // 2) Durumu tersine çevir (aktif → pasif, pasif → aktif)
            paylasim.AktifMi = !paylasim.AktifMi;

            // 3) Yeni duruma göre log ve ekranda gösterilecek mesajı hazırla
            string logDurum;
            string mesaj;
            if (paylasim.AktifMi)
            {
                logDurum = "aktif edildi";
                mesaj = "Paylaşım aktif edildi.";
            }
            else
            {
                logDurum = "iptal edildi";
                mesaj = "Paylaşım iptal edildi.";
            }

            // 4) İşlemi logla ve değişiklikleri kaydet
            await _loglar.LogEkle(User.KullaniciId(), "Paylaşım Durumu", $"#{id} numaralı paylaşım {logDurum}.");
            await _paylasimlar.SaveAsync();
            return Json(new { basarili = true, aktifMi = paylasim.AktifMi, mesaj = mesaj });
        }

        // POST /Admin/Paylasimlar/Sil (AJAX ile çağrılır)
        // Paylaşım kaydını siler (dosyanın kendisi silinmez). JSON { basarili, mesaj } döndürür.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            // 1) Paylaşımı bul; yoksa hata mesajı dön
            var paylasim = await _paylasimlar.GetByIdAsync(id);
            if (paylasim == null)
            {
                return Json(new { basarili = false, mesaj = "Paylaşım bulunamadı." });
            }

            // 2) Sil, logla ve kaydet
            _paylasimlar.Delete(paylasim);
            await _loglar.LogEkle(User.KullaniciId(), "Paylaşım Silme", $"#{id} numaralı paylaşım silindi.");
            await _paylasimlar.SaveAsync();
            return Json(new { basarili = true, mesaj = "Paylaşım silindi." });
        }
    }
}
