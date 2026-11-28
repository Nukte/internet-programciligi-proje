using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    public class PaylasimlarController : AdminBaseController
    {
        private readonly IRepository<Paylasim> _paylasimlar;
        private readonly IRepository<IslemLog> _loglar;

        public PaylasimlarController(IRepository<Paylasim> paylasimlar, IRepository<IslemLog> loglar)
        {
            _paylasimlar = paylasimlar;
            _loglar = loglar;
        }

        public async Task<IActionResult> Index()
        {
            var liste = await _paylasimlar.GetAllAsync(null, p => p.Dosya!.Kullanici);
            return View(liste.OrderByDescending(p => p.OlusturmaTarihi).ToList());
        }

        // AJAX: paylaşım linkini iptal eder veya yeniden açar
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumDegistir(int id)
        {
            var paylasim = await _paylasimlar.GetByIdAsync(id);
            if (paylasim == null) return Json(new { basarili = false, mesaj = "Paylaşım bulunamadı." });

            paylasim.AktifMi = !paylasim.AktifMi;
            await _loglar.LogEkle(User.KullaniciId(), "Paylaşım Durumu", $"#{id} numaralı paylaşım {(paylasim.AktifMi ? "aktif edildi" : "iptal edildi")}.");
            await _paylasimlar.SaveAsync();
            return Json(new { basarili = true, aktifMi = paylasim.AktifMi, mesaj = paylasim.AktifMi ? "Paylaşım aktif edildi." : "Paylaşım iptal edildi." });
        }

        // AJAX: paylaşım kaydını siler
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var paylasim = await _paylasimlar.GetByIdAsync(id);
            if (paylasim == null) return Json(new { basarili = false, mesaj = "Paylaşım bulunamadı." });

            _paylasimlar.Delete(paylasim);
            await _loglar.LogEkle(User.KullaniciId(), "Paylaşım Silme", $"#{id} numaralı paylaşım silindi.");
            await _paylasimlar.SaveAsync();
            return Json(new { basarili = true, mesaj = "Paylaşım silindi." });
        }
    }
}
