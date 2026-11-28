using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Controllers
{
    public class HesapController : Controller
    {
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<IslemLog> _loglar;
        private readonly PasswordHasher<Kullanici> _hasher = new();

        public HesapController(IRepository<Kullanici> kullanicilar, IRepository<IslemLog> loglar)
        {
            _kullanicilar = kullanicilar;
            _loglar = loglar;
        }

        [HttpGet]
        public IActionResult Giris(string? returnUrl) => View(new GirisVM { ReturnUrl = returnUrl });

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(GirisVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var email = vm.Email.Trim().ToLower();
            var kullanici = await _kullanicilar.GetAsync(k => k.Email == email);
            if (kullanici == null ||
                _hasher.VerifyHashedPassword(kullanici, kullanici.SifreHash, vm.Sifre) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(vm);
            }
            if (!kullanici.AktifMi)
            {
                ModelState.AddModelError("", "Hesabınız pasif durumdadır. Yönetici ile iletişime geçin.");
                return View(vm);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                new(ClaimTypes.Name, kullanici.AdSoyad),
                new(ClaimTypes.Email, kullanici.Email),
                new(ClaimTypes.Role, kullanici.Rol)
            };
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties { IsPersistent = vm.BeniHatirla });

            await _loglar.LogEkle(kullanici.Id, "Giriş", $"{kullanici.Email} sisteme giriş yaptı.");
            await _loglar.SaveAsync();

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return Redirect(vm.ReturnUrl);
            return kullanici.Rol == Roller.Admin
                ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
                : RedirectToAction("Index", "Dosyalar");
        }

        [HttpGet]
        public IActionResult Kayit() => View(new KayitVM());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var email = vm.Email.Trim().ToLower();
            if (await _kullanicilar.CountAsync(k => k.Email == email) > 0)
            {
                ModelState.AddModelError(nameof(vm.Email), "Bu e-posta adresi zaten kayıtlı.");
                return View(vm);
            }

            var kullanici = new Kullanici { AdSoyad = vm.AdSoyad.Trim(), Email = email, Rol = Roller.Uye };
            kullanici.SifreHash = _hasher.HashPassword(kullanici, vm.Sifre);
            await _kullanicilar.AddAsync(kullanici);
            await _loglar.LogEkle(null, "Kayıt", $"{email} adresiyle yeni üye kaydı oluşturuldu.");
            await _kullanicilar.SaveAsync();

            TempData["Mesaj"] = "Kaydınız oluşturuldu, giriş yapabilirsiniz.";
            return RedirectToAction(nameof(Giris));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult ErisimEngellendi() => View();
    }
}
