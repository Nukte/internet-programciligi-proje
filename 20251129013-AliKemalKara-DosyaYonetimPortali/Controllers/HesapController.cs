using _20251129013_AliKemalKara_DosyaYonetimPortali.Helpers;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Controllers
{
    // Üyelik işlemleri: giriş, kayıt, çıkış ve erişim engellendi sayfası.
    // Cookie bazlı oturum burada açılır (SignInAsync) ve kapatılır (SignOutAsync).
    public class HesapController : Controller
    {
        private readonly IRepository<Kullanici> _kullanicilar;
        private readonly IRepository<IslemLog> _loglar;
        private readonly IMapper _mapper;

        // Şifreleri hash'lemek ve doğrulamak için (PBKDF2 + rastgele salt)
        private readonly PasswordHasher<Kullanici> _hasher = new();

        // Repository'ler ve AutoMapper Dependency Injection ile gelir (Program.cs'te kayıtlı)
        public HesapController(IRepository<Kullanici> kullanicilar, IRepository<IslemLog> loglar, IMapper mapper)
        {
            _kullanicilar = kullanicilar;
            _loglar = loglar;
            _mapper = mapper;
        }

        // GET /Hesap/Giris : giriş formunu gösterir.
        // returnUrl: kullanıcı korumalı bir sayfaya girmeye çalıştıysa, girişten sonra oraya döneriz.
        [HttpGet]
        public IActionResult Giris(string? returnUrl)
        {
            var vm = new GirisVM();
            vm.ReturnUrl = returnUrl;
            return View(vm);
        }

        // POST /Hesap/Giris : e-posta ve şifreyi kontrol eder, doğruysa cookie'yi yazar.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Giris(GirisVM vm)
        {
            // 1) Form kurallarına (zorunlu alanlar, e-posta formatı) uymuyorsa formu hatalarla geri göster
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // 2) Kullanıcıyı e-postasına göre bul (e-postaları hep küçük harfle saklıyoruz)
            var email = vm.Email.Trim().ToLower();
            var kullanici = await _kullanicilar.GetAsync(k => k.Email == email);

            // 3) Kullanıcı yoksa veya şifre yanlışsa aynı mesajı ver
            //    (hangisinin yanlış olduğunu söylemiyoruz ki kayıtlı e-postalar öğrenilemesin)
            if (kullanici == null)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(vm);
            }

            var sifreSonucu = _hasher.VerifyHashedPassword(kullanici, kullanici.SifreHash, vm.Sifre);
            if (sifreSonucu == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(vm);
            }

            // 4) Yönetici hesabı pasif yaptıysa giriş yapamaz
            if (!kullanici.AktifMi)
            {
                ModelState.AddModelError("", "Hesabınız pasif durumdadır. Yönetici ile iletişime geçin.");
                return View(vm);
            }

            // 5) Cookie'de saklanacak bilgiler (claim): Id, ad, e-posta ve rol
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                new Claim(ClaimTypes.Name, kullanici.AdSoyad),
                new Claim(ClaimTypes.Email, kullanici.Email),
                new Claim(ClaimTypes.Role, kullanici.Rol)
            };

            // 6) Claim'lerden kimlik oluştur ve cookie'yi tarayıcıya yaz
            var kimlik = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(kimlik);

            var ayarlar = new AuthenticationProperties();
            ayarlar.IsPersistent = vm.BeniHatirla; // "Beni hatırla" seçiliyse tarayıcı kapanınca da cookie kalır

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, ayarlar);

            // 7) İşlem geçmişine kaydet
            await _loglar.LogEkle(kullanici.Id, "Giriş", $"{kullanici.Email} sisteme giriş yaptı.");
            await _loglar.SaveAsync();

            // 8) Yönlendirme: önce gitmek istediği sayfa (sadece kendi sitemizin adresiyse), yoksa role göre
            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            {
                return Redirect(vm.ReturnUrl);
            }

            if (kullanici.Rol == Roller.Admin)
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }

            return RedirectToAction("Index", "Dosyalar");
        }

        // GET /Hesap/Kayit : boş kayıt formunu gösterir.
        [HttpGet]
        public IActionResult Kayit()
        {
            return View(new KayitVM());
        }

        // POST /Hesap/Kayit : yeni üye oluşturur.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Kayit(KayitVM vm)
        {
            // 1) Form kuralları (şifre en az 6 karakter, şifreler eşleşmeli vb.)
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // 2) Aynı e-posta ile ikinci kayıt olmasın
            var email = vm.Email.Trim().ToLower();
            var ayniEmailSayisi = await _kullanicilar.CountAsync(k => k.Email == email);
            if (ayniEmailSayisi > 0)
            {
                ModelState.AddModelError(nameof(vm.Email), "Bu e-posta adresi zaten kayıtlı.");
                return View(vm);
            }

            // 3) AutoMapper: formdaki AdSoyad ve Email'i yeni bir Kullanici nesnesine kopyalar
            var kullanici = _mapper.Map<Kullanici>(vm);
            kullanici.AdSoyad = kullanici.AdSoyad.Trim();
            kullanici.Email = email;
            kullanici.Rol = Roller.Uye; // Kayıt olan herkes normal üyedir

            // 4) Şifre asla açık metin saklanmaz, hash'lenir
            kullanici.SifreHash = _hasher.HashPassword(kullanici, vm.Sifre);

            // 5) Ekle + log ekle, ikisini tek SaveAsync ile kaydet
            await _kullanicilar.AddAsync(kullanici);
            await _loglar.LogEkle(null, "Kayıt", $"{email} adresiyle yeni üye kaydı oluşturuldu.");
            await _kullanicilar.SaveAsync();

            TempData["Mesaj"] = "Kaydınız oluşturuldu, giriş yapabilirsiniz.";
            return RedirectToAction(nameof(Giris));
        }

        // POST /Hesap/Cikis : cookie'yi siler, oturumu kapatır.
        // POST olmasının sebebi: başka bir site gizli bir link ile kullanıcıyı çıkış yaptıramasın.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // Giriş yapmış ama yetkisi olmayan kullanıcı (ör. üye /Admin'e girerse) buraya yönlendirilir.
        public IActionResult ErisimEngellendi()
        {
            return View();
        }
    }
}
