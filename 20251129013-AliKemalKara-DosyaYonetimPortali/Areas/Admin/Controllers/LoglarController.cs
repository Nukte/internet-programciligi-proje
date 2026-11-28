using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    public class LoglarController : AdminBaseController
    {
        private readonly IRepository<IslemLog> _loglar;

        public LoglarController(IRepository<IslemLog> loglar)
        {
            _loglar = loglar;
        }

        // Son 200 kayıt gösteriliyor; kayıt sayısı artarsa sayfalama eklenmeli
        public async Task<IActionResult> Index(string? q)
        {
            q = q?.Trim();
            ViewBag.Q = q;

            List<IslemLog> loglar;
            if (string.IsNullOrEmpty(q))
            {
                loglar = await _loglar.GetSonAsync(l => l.Tarih, 200, null, l => l.Kullanici);
            }
            else
            {
                loglar = await _loglar.GetSonAsync(l => l.Tarih, 200, l => l.Islem.Contains(q) || l.Aciklama.Contains(q), l => l.Kullanici);
            }

            return View(loglar);
        }
    }
}
