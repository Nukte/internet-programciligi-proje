using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    // Admin panelindeki "İşlem Logları" sayfası (/Admin/Loglar).
    // Sistemde yapılan işlemlerin (giriş, yükleme, silme vb.) kayıtlarını listeler.
    public class LoglarController : AdminBaseController
    {
        private readonly IRepository<IslemLog> _loglar;

        // Repository Dependency Injection ile otomatik gelir
        public LoglarController(IRepository<IslemLog> loglar)
        {
            _loglar = loglar;
        }

        // GET /Admin/Loglar?q=...
        // Son 200 işlem kaydını yapan kullanıcıyla birlikte gösterir. q verilirse işlem adı/açıklamada arar.
        // Not: kayıt sayısı artarsa sayfalama eklenmeli
        public async Task<IActionResult> Index(string? q)
        {
            // Arama metninin başındaki/sonundaki boşlukları at (q boşsa null kalır)
            if (q != null)
            {
                q = q.Trim();
            }
            ViewBag.Q = q;

            List<IslemLog> loglar;
            if (string.IsNullOrEmpty(q))
            {
                // Arama yok: en yeni 200 kayıt
                loglar = await _loglar.GetSonAsync(l => l.Tarih, 200, null, l => l.Kullanici);
            }
            else
            {
                // Arama var: işlem adında veya açıklamasında q geçen en yeni 200 kayıt
                loglar = await _loglar.GetSonAsync(l => l.Tarih, 200, l => l.Islem.Contains(q) || l.Aciklama.Contains(q), l => l.Kullanici);
            }

            return View(loglar);
        }
    }
}
