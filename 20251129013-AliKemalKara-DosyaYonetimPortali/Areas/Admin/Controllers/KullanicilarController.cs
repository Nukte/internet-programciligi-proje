using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    public class KullanicilarController : AdminBaseController
    {
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<Dosya> _dosyalar;
        private readonly IRepository<IslemLog> _loglar;
        private readonly IWebHostEnvironment _env;
        private readonly PasswordHasher<Kullanici> _hasher = new();

        public KullanicilarController(IRepository<Kullanici> kullanicilar, IRepository<Dosya> dosyalar,
            IRepository<IslemLog> loglar, IWebHostEnvironment env)
        {
            _kullanicilar = kullanicilar;
            _dosyalar = dosyalar;
            _loglar = loglar;
            _env = env;
        }

        public async Task<IActionResult> Index(string? q)
        {
            List<Kullanici> liste;
            if (string.IsNullOrWhiteSpace(q))
            {
                liste = await _kullanicilar.GetAllAsync(null, k => k.Dosyalar);
            }
            else
            {
                liste = await _kullanicilar.GetAllAsync(k => k.AdSoyad.Contains(q) || k.Email.Contains(q), k => k.Dosyalar);
            }

            ViewBag.Q = q;
            return View(liste.OrderBy(k => k.AdSoyad).Select(k => new KullaniciListeVM
            {
                Kullanici = k,
                DosyaSayisi = k.Dosyalar.Count(d => !d.SilindiMi),
                KullanilanByte = k.Dosyalar.Sum(d => d.BoyutByte)
            }).ToList());
        }

        [HttpGet]
        public IActionResult Ekle() => View("Form", new KullaniciFormVM());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(KullaniciFormVM vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Sifre))
                ModelState.AddModelError(nameof(vm.Sifre), "Yeni kullanıcı için şifre zorunludur.");
            await EmailKontrol(vm);
            if (!ModelState.IsValid) return View("Form", vm);

            var kullanici = new Kullanici();
            FormuAktar(vm, kullanici);
            kullanici.SifreHash = _hasher.HashPassword(kullanici, vm.Sifre!);
            await _kullanicilar.AddAsync(kullanici);
            await _loglar.LogEkle(User.KullaniciId(), "Kullanıcı Ekleme", $"{kullanici.Email} kullanıcısı eklendi.");
            await _kullanicilar.SaveAsync();

            TempData["Mesaj"] = "Kullanıcı eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var k = await _kullanicilar.GetByIdAsync(id);
            if (k == null) return NotFound();
            return View("Form", new KullaniciFormVM
            {
                Id = k.Id, AdSoyad = k.AdSoyad, Email = k.Email, Rol = k.Rol, KotaMB = k.KotaMB, AktifMi = k.AktifMi
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(KullaniciFormVM vm)
        {
            var kullanici = await _kullanicilar.GetByIdAsync(vm.Id);
            if (kullanici == null) return NotFound();
            await EmailKontrol(vm);
            if (kullanici.Id == User.KullaniciId() && (vm.Rol != Roller.Admin || !vm.AktifMi))
                ModelState.AddModelError("", "Kendi yönetici yetkinizi veya hesabınızı pasif yapamazsınız.");
            if (!ModelState.IsValid) return View("Form", vm);

            FormuAktar(vm, kullanici);
            if (!string.IsNullOrWhiteSpace(vm.Sifre))
                kullanici.SifreHash = _hasher.HashPassword(kullanici, vm.Sifre);
            _kullanicilar.Update(kullanici);
            await _loglar.LogEkle(User.KullaniciId(), "Kullanıcı Güncelleme", $"{kullanici.Email} kullanıcısı güncellendi.");
            await _kullanicilar.SaveAsync();

            TempData["Mesaj"] = "Kullanıcı güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // AJAX: kullanıcıyı aktif/pasif yapar
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumDegistir(int id)
        {
            var kullanici = await _kullanicilar.GetByIdAsync(id);
            if (kullanici == null) return Json(new { basarili = false, mesaj = "Kullanıcı bulunamadı." });
            if (kullanici.Id == User.KullaniciId()) return Json(new { basarili = false, mesaj = "Kendi hesabınızı pasif yapamazsınız." });

            kullanici.AktifMi = !kullanici.AktifMi;
            _kullanicilar.Update(kullanici);
            await _loglar.LogEkle(User.KullaniciId(), "Kullanıcı Durumu",
                $"{kullanici.Email} {(kullanici.AktifMi ? "aktif" : "pasif")} yapıldı.");
            await _kullanicilar.SaveAsync();

            return Json(new { basarili = true, aktifMi = kullanici.AktifMi, mesaj = $"{kullanici.AdSoyad} {(kullanici.AktifMi ? "aktif" : "pasif")} yapıldı." });
        }

        // AJAX: kullanıcıyı, dosyalarını ve klasörlerini siler
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var kullanici = await _kullanicilar.GetByIdAsync(id);
            if (kullanici == null) return Json(new { basarili = false, mesaj = "Kullanıcı bulunamadı." });
            if (kullanici.Id == User.KullaniciId()) return Json(new { basarili = false, mesaj = "Kendi hesabınızı silemezsiniz." });

            var dosyalar = await _dosyalar.GetAllAsync(d => d.KullaniciId == id);
            _kullanicilar.Delete(kullanici); // dosya, klasör ve paylaşımlar veritabanında cascade ile silinir
            await _loglar.LogEkle(User.KullaniciId(), "Kullanıcı Silme", $"{kullanici.Email} kullanıcısı ve {dosyalar.Count} dosyası silindi.");
            await _kullanicilar.SaveAsync();
            foreach (var d in dosyalar) _env.DiskSil(d.KayitliAd);

            return Json(new { basarili = true, mesaj = "Kullanıcı silindi." });
        }

        private async Task EmailKontrol(KullaniciFormVM vm)
        {
            var email = vm.Email.Trim().ToLower();
            if (await _kullanicilar.CountAsync(k => k.Email == email && k.Id != vm.Id) > 0)
                ModelState.AddModelError(nameof(vm.Email), "Bu e-posta adresi başka bir kullanıcıya ait.");
        }

        private static void FormuAktar(KullaniciFormVM vm, Kullanici k)
        {
            k.AdSoyad = vm.AdSoyad.Trim();
            k.Email = vm.Email.Trim().ToLower();
            k.Rol = vm.Rol == Roller.Admin ? Roller.Admin : Roller.Uye;
            k.KotaMB = vm.KotaMB;
            k.AktifMi = vm.AktifMi;
        }
    }
}
