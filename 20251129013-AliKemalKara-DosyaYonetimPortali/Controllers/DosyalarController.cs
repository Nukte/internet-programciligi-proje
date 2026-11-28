using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Controllers
{
    [Authorize]
    public class DosyalarController : Controller
    {
        public const long MaksBoyut = 20 * 1024 * 1024; // 20 MB
        public static readonly string[] IzinliUzantilar =
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".csv",
            ".jpg", ".jpeg", ".png", ".gif", ".webp", ".zip", ".rar", ".7z", ".mp3", ".mp4"
        };

        private readonly IRepository<Dosya> _dosyalar;
        private readonly IRepository<Klasor> _klasorler;
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<Paylasim> _paylasimlar;
        private readonly IRepository<IslemLog> _loglar;
        private readonly IWebHostEnvironment _env;

        public DosyalarController(IRepository<Dosya> dosyalar, IRepository<Klasor> klasorler, IRepository<Kullanici> kullanicilar,
            IRepository<Paylasim> paylasimlar, IRepository<IslemLog> loglar, IWebHostEnvironment env)
        {
            _dosyalar = dosyalar;
            _klasorler = klasorler;
            _kullanicilar = kullanicilar;
            _paylasimlar = paylasimlar;
            _loglar = loglar;
            _env = env;
        }

        // Giriş yapmış kullanıcının Id'si (cookie'deki claim'den okunur)
        private int GirisYapanId => User.KullaniciId();

        public async Task<IActionResult> Index(int? klasorId)
        {
            var tumKlasorler = await _klasorler.GetAllAsync(k => k.KullaniciId == GirisYapanId);
            var aktif = tumKlasorler.FirstOrDefault(k => k.Id == klasorId);
            if (klasorId != null && aktif == null) return NotFound();

            // Breadcrumb: aktif klasörden başlayıp üst klasörlere doğru çıkıyoruz
            var yol = new List<Klasor>();
            var klasor = aktif;
            while (klasor != null)
            {
                yol.Insert(0, klasor);
                klasor = tumKlasorler.FirstOrDefault(x => x.Id == klasor.UstKlasorId);
            }

            var kullanici = await _kullanicilar.GetByIdAsync(GirisYapanId);
            var vm = new DosyalarimVM
            {
                AktifKlasor = aktif,
                Yol = yol,
                AltKlasorler = tumKlasorler.Where(k => k.UstKlasorId == klasorId).OrderBy(k => k.Ad).ToList(),
                Dosyalar = (await _dosyalar.GetAllAsync(d => d.KullaniciId == GirisYapanId && d.KlasorId == klasorId && !d.SilindiMi))
                    .OrderByDescending(d => d.YuklenmeTarihi).ToList(),
                KullanilanByte = await _dosyalar.SumAsync(d => d.BoyutByte, d => d.KullaniciId == GirisYapanId),
                KotaMB = kullanici!.KotaMB
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Yukle(IFormFile? dosya, int? klasorId)
        {
            if (dosya == null || dosya.Length == 0)
                return Hata("Lütfen bir dosya seçin.", klasorId);

            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!IzinliUzantilar.Contains(uzanti))
                return Hata($"{uzanti} uzantılı dosyalar yüklenemez.", klasorId);
            if (dosya.Length > MaksBoyut)
                return Hata("Dosya boyutu en fazla 20 MB olabilir.", klasorId);
            if (klasorId != null && await _klasorler.CountAsync(k => k.Id == klasorId && k.KullaniciId == GirisYapanId) == 0)
                return NotFound();

            var kullanici = await _kullanicilar.GetByIdAsync(GirisYapanId);
            var kullanilan = await _dosyalar.SumAsync(d => d.BoyutByte, d => d.KullaniciId == GirisYapanId);
            if (kullanilan + dosya.Length > kullanici!.KotaMB * 1024L * 1024)
                return Hata("Depolama kotanız doldu. Çöp kutusunu boşaltabilir veya yöneticiden kota isteyebilirsiniz.", klasorId);

            var kayitliAd = Guid.NewGuid().ToString("N") + uzanti;
            await using (var stream = System.IO.File.Create(_env.DosyaYolu(kayitliAd)))
                await dosya.CopyToAsync(stream);

            new FileExtensionContentTypeProvider().TryGetContentType(dosya.FileName, out var tip);
            await _dosyalar.AddAsync(new Dosya
            {
                OrijinalAd = Path.GetFileName(dosya.FileName),
                KayitliAd = kayitliAd,
                Uzanti = uzanti,
                IcerikTipi = tip ?? "application/octet-stream",
                BoyutByte = dosya.Length,
                KlasorId = klasorId,
                KullaniciId = GirisYapanId
            });
            await _loglar.LogEkle(GirisYapanId, "Dosya Yükleme", $"{User.Identity!.Name} '{dosya.FileName}' dosyasını yükledi.");
            await _dosyalar.SaveAsync();

            TempData["Mesaj"] = "Dosya yüklendi.";
            return RedirectToAction(nameof(Index), new { klasorId });
        }

        public async Task<IActionResult> Indir(int id)
        {
            var dosya = await _dosyalar.GetByIdAsync(id);
            if (dosya == null || (dosya.KullaniciId != GirisYapanId && !User.IsInRole(Roller.Admin))) return NotFound();
            return PhysicalFile(_env.DosyaYolu(dosya.KayitliAd), dosya.IcerikTipi, dosya.OrijinalAd);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> KlasorOlustur(string ad, int? ustKlasorId)
        {
            ad = (ad ?? "").Trim();
            if (ad.Length == 0 || ad.Length > 100) return Hata("Klasör adı 1-100 karakter olmalıdır.", ustKlasorId);
            if (ustKlasorId != null && await _klasorler.CountAsync(k => k.Id == ustKlasorId && k.KullaniciId == GirisYapanId) == 0)
                return NotFound();

            await _klasorler.AddAsync(new Klasor { Ad = ad, UstKlasorId = ustKlasorId, KullaniciId = GirisYapanId });
            await _loglar.LogEkle(GirisYapanId, "Klasör Oluşturma", $"{User.Identity!.Name} '{ad}' klasörünü oluşturdu.");
            await _klasorler.SaveAsync();
            return RedirectToAction(nameof(Index), new { klasorId = ustKlasorId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> KlasorSil(int id)
        {
            var klasor = await _klasorler.GetAsync(k => k.Id == id && k.KullaniciId == GirisYapanId);
            if (klasor == null) return NotFound();
            if (await _klasorler.CountAsync(k => k.UstKlasorId == id) > 0 || await _dosyalar.CountAsync(d => d.KlasorId == id) > 0)
                return Hata("Sadece boş klasörler silinebilir (çöp kutusundaki dosyalar dahil).", klasor.UstKlasorId);

            _klasorler.Delete(klasor);
            await _loglar.LogEkle(GirisYapanId, "Klasör Silme", $"{User.Identity!.Name} '{klasor.Ad}' klasörünü sildi.");
            await _klasorler.SaveAsync();
            return RedirectToAction(nameof(Index), new { klasorId = klasor.UstKlasorId });
        }

        // AJAX: dosyayı çöp kutusuna taşır
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CopeTasi(int id)
        {
            var dosya = await _dosyalar.GetAsync(d => d.Id == id && d.KullaniciId == GirisYapanId);
            if (dosya == null) return Json(new { basarili = false, mesaj = "Dosya bulunamadı." });

            dosya.SilindiMi = true;
            dosya.SilinmeTarihi = DateTime.Now;
            await _loglar.LogEkle(GirisYapanId, "Çöpe Taşıma", $"{User.Identity!.Name} '{dosya.OrijinalAd}' dosyasını çöpe taşıdı.");
            await _dosyalar.SaveAsync();
            return Json(new { basarili = true, mesaj = "Dosya çöp kutusuna taşındı." });
        }

        public async Task<IActionResult> CopKutusu()
        {
            var liste = await _dosyalar.GetAllAsync(d => d.KullaniciId == GirisYapanId && d.SilindiMi);
            return View(liste.OrderByDescending(d => d.SilinmeTarihi).ToList());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> GeriAl(int id)
        {
            var dosya = await _dosyalar.GetAsync(d => d.Id == id && d.KullaniciId == GirisYapanId && d.SilindiMi);
            if (dosya == null) return NotFound();

            dosya.SilindiMi = false;
            dosya.SilinmeTarihi = null;
            await _loglar.LogEkle(GirisYapanId, "Geri Alma", $"{User.Identity!.Name} '{dosya.OrijinalAd}' dosyasını geri aldı.");
            await _dosyalar.SaveAsync();
            TempData["Mesaj"] = "Dosya geri alındı.";
            return RedirectToAction(nameof(CopKutusu));
        }

        // AJAX: çöp kutusundaki dosyayı kalıcı olarak siler
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> KaliciSil(int id)
        {
            var dosya = await _dosyalar.GetAsync(d => d.Id == id && d.KullaniciId == GirisYapanId && d.SilindiMi);
            if (dosya == null) return Json(new { basarili = false, mesaj = "Dosya bulunamadı." });

            _dosyalar.Delete(dosya);
            await _loglar.LogEkle(GirisYapanId, "Kalıcı Silme", $"{User.Identity!.Name} '{dosya.OrijinalAd}' dosyasını kalıcı olarak sildi.");
            await _dosyalar.SaveAsync();
            _env.DiskSil(dosya.KayitliAd);
            return Json(new { basarili = true, mesaj = "Dosya kalıcı olarak silindi." });
        }

        // AJAX: 7 gün geçerli paylaşım linki oluşturur
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Paylas(int id)
        {
            var dosya = await _dosyalar.GetAsync(d => d.Id == id && d.KullaniciId == GirisYapanId && !d.SilindiMi);
            if (dosya == null) return Json(new { basarili = false, mesaj = "Dosya bulunamadı." });

            var paylasim = new Paylasim { DosyaId = id, BitisTarihi = DateTime.Now.AddDays(7) };
            await _paylasimlar.AddAsync(paylasim);
            await _loglar.LogEkle(GirisYapanId, "Paylaşım", $"{User.Identity!.Name} '{dosya.OrijinalAd}' için paylaşım linki oluşturdu.");
            await _paylasimlar.SaveAsync();

            var link = Url.Action(nameof(Paylasilan), "Dosyalar", new { token = paylasim.Token }, Request.Scheme);
            return Json(new { basarili = true, mesaj = "Paylaşım linki oluşturuldu (7 gün geçerli).", link });
        }

        // Paylaşım linki: giriş yapmadan indirilebilir
        [AllowAnonymous, HttpGet("p/{token}")]
        public async Task<IActionResult> Paylasilan(string token)
        {
            var paylasim = await _paylasimlar.GetAsync(p => p.Token == token, p => p.Dosya);
            if (paylasim == null || !paylasim.AktifMi || paylasim.Dosya!.SilindiMi
                || (paylasim.BitisTarihi != null && paylasim.BitisTarihi < DateTime.Now))
                return NotFound("Paylaşım linki geçersiz veya süresi dolmuş.");

            paylasim.IndirmeSayisi++;
            await _paylasimlar.SaveAsync();
            return PhysicalFile(_env.DosyaYolu(paylasim.Dosya.KayitliAd), paylasim.Dosya.IcerikTipi, paylasim.Dosya.OrijinalAd);
        }

        private IActionResult Hata(string mesaj, int? klasorId)
        {
            TempData["Hata"] = mesaj;
            return RedirectToAction(nameof(Index), new { klasorId });
        }
    }
}
