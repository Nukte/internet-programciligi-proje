using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Controllers
{
    // Kullanıcının kendi dosya işlemleri: listeleme, yükleme, indirme, klasör, çöp kutusu ve paylaşım.
    // [Authorize] sayesinde sadece giriş yapmış kullanıcılar erişebilir.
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
        private int GirisYapanId
        {
            get { return User.KullaniciId(); }
        }

        // GET /Dosyalar?klasorId=5 : "Dosyalarım" sayfası.
        // klasorId boşsa kök klasörü, doluysa o klasörün içini (alt klasörler + dosyalar) gösterir.
        public async Task<IActionResult> Index(int? klasorId)
        {
            // 1) Kullanıcının tüm klasörlerini al, açılmak istenen klasörü bul
            var tumKlasorler = await _klasorler.GetAllAsync(k => k.KullaniciId == GirisYapanId);
            var aktif = tumKlasorler.FirstOrDefault(k => k.Id == klasorId);
            if (klasorId != null && aktif == null)
            {
                return NotFound();
            }

            // 2) Breadcrumb: aktif klasörden başlayıp üst klasörlere doğru çıkıyoruz
            var yol = new List<Klasor>();
            var klasor = aktif;
            while (klasor != null)
            {
                yol.Insert(0, klasor);
                klasor = tumKlasorler.FirstOrDefault(x => x.Id == klasor.UstKlasorId);
            }

            // 3) Bu klasördeki alt klasörler (ada göre) ve çöpte olmayan dosyalar (yeniden eskiye)
            var kullanici = await _kullanicilar.GetByIdAsync(GirisYapanId);
            var altKlasorler = tumKlasorler.Where(k => k.UstKlasorId == klasorId).OrderBy(k => k.Ad).ToList();
            var klasordekiDosyalar = await _dosyalar.GetAllAsync(d => d.KullaniciId == GirisYapanId && d.KlasorId == klasorId && !d.SilindiMi);
            var siraliDosyalar = klasordekiDosyalar.OrderByDescending(d => d.YuklenmeTarihi).ToList();

            // 4) Kota göstergesi için kullanıcının toplam kullandığı alan (çöptekiler dahil)
            var kullanilanByte = await _dosyalar.SumAsync(d => d.BoyutByte, d => d.KullaniciId == GirisYapanId);

            var vm = new DosyalarimVM
            {
                AktifKlasor = aktif,
                Yol = yol,
                AltKlasorler = altKlasorler,
                Dosyalar = siraliDosyalar,
                KullanilanByte = kullanilanByte,
                KotaMB = kullanici!.KotaMB
            };
            return View(vm);
        }

        // POST: Dosya yükleme formu. Uzantı, boyut ve kota kontrolünden sonra dosyayı diske ve veritabanına kaydeder.
        // Sonunda aynı klasörün sayfasına geri yönlendirir.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Yukle(IFormFile? dosya, int? klasorId)
        {
            // 1) Dosya seçilmiş mi?
            if (dosya == null || dosya.Length == 0)
            {
                return Hata("Lütfen bir dosya seçin.", klasorId);
            }

            // 2) Uzantı ve boyut kontrolü
            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!IzinliUzantilar.Contains(uzanti))
            {
                return Hata($"{uzanti} uzantılı dosyalar yüklenemez.", klasorId);
            }
            if (dosya.Length > MaksBoyut)
            {
                return Hata("Dosya boyutu en fazla 20 MB olabilir.", klasorId);
            }

            // 3) Hedef klasör bu kullanıcıya ait mi?
            if (klasorId != null && await _klasorler.CountAsync(k => k.Id == klasorId && k.KullaniciId == GirisYapanId) == 0)
            {
                return NotFound();
            }

            // 4) Kota kontrolü: kullanılan + yeni dosya, kotayı (MB -> byte) aşmamalı
            var kullanici = await _kullanicilar.GetByIdAsync(GirisYapanId);
            var kullanilan = await _dosyalar.SumAsync(d => d.BoyutByte, d => d.KullaniciId == GirisYapanId);
            if (kullanilan + dosya.Length > kullanici!.KotaMB * 1024L * 1024)
            {
                return Hata("Depolama kotanız doldu. Çöp kutusunu boşaltabilir veya yöneticiden kota isteyebilirsiniz.", klasorId);
            }

            // 5) Dosyayı benzersiz bir adla (Guid) diske yaz
            var kayitliAd = Guid.NewGuid().ToString("N") + uzanti;
            await using (var stream = System.IO.File.Create(_env.DosyaYolu(kayitliAd)))
            {
                await dosya.CopyToAsync(stream);
            }

            // 6) İçerik tipini (MIME) bul; bulunamazsa genel tip kullan
            new FileExtensionContentTypeProvider().TryGetContentType(dosya.FileName, out var tip);
            if (tip == null)
            {
                tip = "application/octet-stream";
            }

            // 7) Veritabanı kaydı + log
            await _dosyalar.AddAsync(new Dosya
            {
                OrijinalAd = Path.GetFileName(dosya.FileName),
                KayitliAd = kayitliAd,
                Uzanti = uzanti,
                IcerikTipi = tip,
                BoyutByte = dosya.Length,
                KlasorId = klasorId,
                KullaniciId = GirisYapanId
            });
            await _loglar.LogEkle(GirisYapanId, "Dosya Yükleme", $"{User.Identity!.Name} '{dosya.FileName}' dosyasını yükledi.");
            await _dosyalar.SaveAsync();

            TempData["Mesaj"] = "Dosya yüklendi.";
            return RedirectToAction(nameof(Index), new { klasorId });
        }

        // GET /Dosyalar/Indir/5 : Dosyayı indirir. Sadece dosyanın sahibi veya Admin indirebilir.
        public async Task<IActionResult> Indir(int id)
        {
            var dosya = await _dosyalar.GetByIdAsync(id);
            if (dosya == null)
            {
                return NotFound();
            }
            // Başkasının dosyasıysa ve Admin değilse, dosya yokmuş gibi davran
            if (dosya.KullaniciId != GirisYapanId && !User.IsInRole(Roller.Admin))
            {
                return NotFound();
            }
            return PhysicalFile(_env.DosyaYolu(dosya.KayitliAd), dosya.IcerikTipi, dosya.OrijinalAd);
        }

        // POST: Yeni klasör oluşturur (ustKlasorId boşsa kökte). Sonra üst klasörün sayfasına döner.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> KlasorOlustur(string ad, int? ustKlasorId)
        {
            // 1) Adı temizle ve uzunluğunu kontrol et (ad boş gelirse "" kabul edilir)
            if (ad == null)
            {
                ad = "";
            }
            ad = ad.Trim();
            if (ad.Length == 0 || ad.Length > 100)
            {
                return Hata("Klasör adı 1-100 karakter olmalıdır.", ustKlasorId);
            }

            // 2) Üst klasör bu kullanıcıya ait mi?
            if (ustKlasorId != null && await _klasorler.CountAsync(k => k.Id == ustKlasorId && k.KullaniciId == GirisYapanId) == 0)
            {
                return NotFound();
            }

            // 3) Klasörü ve log kaydını ekle, kaydet
            await _klasorler.AddAsync(new Klasor { Ad = ad, UstKlasorId = ustKlasorId, KullaniciId = GirisYapanId });
            await _loglar.LogEkle(GirisYapanId, "Klasör Oluşturma", $"{User.Identity!.Name} '{ad}' klasörünü oluşturdu.");
            await _klasorler.SaveAsync();
            return RedirectToAction(nameof(Index), new { klasorId = ustKlasorId });
        }

        // POST: Klasörü siler. Sadece boş klasörler (alt klasör ve dosya yoksa) silinebilir.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> KlasorSil(int id)
        {
            // 1) Klasör bu kullanıcıya ait mi?
            var klasor = await _klasorler.GetAsync(k => k.Id == id && k.KullaniciId == GirisYapanId);
            if (klasor == null)
            {
                return NotFound();
            }

            // 2) İçi boş mu? (çöp kutusundaki dosyalar da sayılır)
            if (await _klasorler.CountAsync(k => k.UstKlasorId == id) > 0 || await _dosyalar.CountAsync(d => d.KlasorId == id) > 0)
            {
                return Hata("Sadece boş klasörler silinebilir (çöp kutusundaki dosyalar dahil).", klasor.UstKlasorId);
            }

            // 3) Sil, logla, kaydet
            _klasorler.Delete(klasor);
            await _loglar.LogEkle(GirisYapanId, "Klasör Silme", $"{User.Identity!.Name} '{klasor.Ad}' klasörünü sildi.");
            await _klasorler.SaveAsync();
            return RedirectToAction(nameof(Index), new { klasorId = klasor.UstKlasorId });
        }

        // AJAX: dosyayı çöp kutusuna taşır (silmez, sadece SilindiMi işaretler). JSON { basarili, mesaj } döner.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CopeTasi(int id)
        {
            var dosya = await _dosyalar.GetAsync(d => d.Id == id && d.KullaniciId == GirisYapanId);
            if (dosya == null)
            {
                return Json(new { basarili = false, mesaj = "Dosya bulunamadı." });
            }

            dosya.SilindiMi = true;
            dosya.SilinmeTarihi = DateTime.Now;
            await _loglar.LogEkle(GirisYapanId, "Çöpe Taşıma", $"{User.Identity!.Name} '{dosya.OrijinalAd}' dosyasını çöpe taşıdı.");
            await _dosyalar.SaveAsync();
            return Json(new { basarili = true, mesaj = "Dosya çöp kutusuna taşındı." });
        }

        // GET /Dosyalar/CopKutusu : Kullanıcının çöpteki dosyalarını, en son silinen üstte olacak şekilde listeler.
        public async Task<IActionResult> CopKutusu()
        {
            var liste = await _dosyalar.GetAllAsync(d => d.KullaniciId == GirisYapanId && d.SilindiMi);
            var siraliListe = liste.OrderByDescending(d => d.SilinmeTarihi).ToList();
            return View(siraliListe);
        }

        // POST: Çöpteki dosyayı geri alır, sonra çöp kutusu sayfasına döner.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> GeriAl(int id)
        {
            var dosya = await _dosyalar.GetAsync(d => d.Id == id && d.KullaniciId == GirisYapanId && d.SilindiMi);
            if (dosya == null)
            {
                return NotFound();
            }

            dosya.SilindiMi = false;
            dosya.SilinmeTarihi = null;
            await _loglar.LogEkle(GirisYapanId, "Geri Alma", $"{User.Identity!.Name} '{dosya.OrijinalAd}' dosyasını geri aldı.");
            await _dosyalar.SaveAsync();
            TempData["Mesaj"] = "Dosya geri alındı.";
            return RedirectToAction(nameof(CopKutusu));
        }

        // AJAX: çöp kutusundaki dosyayı kalıcı olarak siler (veritabanından ve diskten). JSON döner.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> KaliciSil(int id)
        {
            var dosya = await _dosyalar.GetAsync(d => d.Id == id && d.KullaniciId == GirisYapanId && d.SilindiMi);
            if (dosya == null)
            {
                return Json(new { basarili = false, mesaj = "Dosya bulunamadı." });
            }

            // Önce veritabanından sil; kayıt başarılı olursa diskteki dosyayı da sil
            _dosyalar.Delete(dosya);
            await _loglar.LogEkle(GirisYapanId, "Kalıcı Silme", $"{User.Identity!.Name} '{dosya.OrijinalAd}' dosyasını kalıcı olarak sildi.");
            await _dosyalar.SaveAsync();
            _env.DiskSil(dosya.KayitliAd);
            return Json(new { basarili = true, mesaj = "Dosya kalıcı olarak silindi." });
        }

        // AJAX: 7 gün geçerli paylaşım linki oluşturur. JSON { basarili, mesaj, link } döner.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Paylas(int id)
        {
            var dosya = await _dosyalar.GetAsync(d => d.Id == id && d.KullaniciId == GirisYapanId && !d.SilindiMi);
            if (dosya == null)
            {
                return Json(new { basarili = false, mesaj = "Dosya bulunamadı." });
            }

            // 1) Paylaşım kaydını oluştur (Token, Paylasim sınıfında otomatik üretilir)
            var paylasim = new Paylasim { DosyaId = id, BitisTarihi = DateTime.Now.AddDays(7) };
            await _paylasimlar.AddAsync(paylasim);
            await _loglar.LogEkle(GirisYapanId, "Paylaşım", $"{User.Identity!.Name} '{dosya.OrijinalAd}' için paylaşım linki oluşturdu.");
            await _paylasimlar.SaveAsync();

            // 2) Tam adresli linki üret (örn. https://site/p/abc123)
            var link = Url.Action(nameof(Paylasilan), "Dosyalar", new { token = paylasim.Token }, Request.Scheme);
            return Json(new { basarili = true, mesaj = "Paylaşım linki oluşturuldu (7 gün geçerli).", link });
        }

        // GET /p/{token} : Paylaşım linki; giriş yapmadan indirilebilir.
        // Link pasifse, dosya çöpteyse veya süresi dolmuşsa 404 döner.
        [AllowAnonymous, HttpGet("p/{token}")]
        public async Task<IActionResult> Paylasilan(string token)
        {
            // 1) Token'a ait paylaşımı dosyasıyla birlikte getir
            var paylasim = await _paylasimlar.GetAsync(p => p.Token == token, p => p.Dosya);

            // 2) Link geçerli mi?
            bool gecersiz = false;
            if (paylasim == null || !paylasim.AktifMi || paylasim.Dosya!.SilindiMi)
            {
                gecersiz = true;
            }
            else if (paylasim.BitisTarihi != null && paylasim.BitisTarihi < DateTime.Now)
            {
                gecersiz = true; // süresi dolmuş
            }
            if (gecersiz)
            {
                return NotFound("Paylaşım linki geçersiz veya süresi dolmuş.");
            }

            // 3) İndirme sayısını artır ve dosyayı gönder
            paylasim!.IndirmeSayisi++;
            await _paylasimlar.SaveAsync();
            return PhysicalFile(_env.DosyaYolu(paylasim.Dosya!.KayitliAd), paylasim.Dosya.IcerikTipi, paylasim.Dosya.OrijinalAd);
        }

        // Hata mesajını TempData'ya koyup ilgili klasörün sayfasına geri yönlendirir
        private IActionResult Hata(string mesaj, int? klasorId)
        {
            TempData["Hata"] = mesaj;
            return RedirectToAction(nameof(Index), new { klasorId });
        }
    }
}
