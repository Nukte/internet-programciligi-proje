using System.Diagnostics;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using FilePortal.Hubs;
using FilePortal.Models;
using FilePortal.Repositories;
using FilePortal.ViewModels;

namespace FilePortal.Controllers
{
    // Ana sayfa, giriş, kayıt, çıkış ve profil işlemleri
    public class HomeController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly ActivityLogRepository _logRepository;
        private readonly INotyfService _notify;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<GeneralHub> _generalHub;

        public HomeController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, RoleManager<AppRole> roleManager,
            ActivityLogRepository logRepository, INotyfService notify, IWebHostEnvironment env, IHubContext<GeneralHub> generalHub)
        {
            _generalHub = generalHub;
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _logRepository = logRepository;
            _notify = notify;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login(string? returnUrl)
        {
            var model = new LoginModel();
            model.ReturnUrl = returnUrl;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1) Kullanıcıyı kullanıcı adına göre bul
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                _notify.Error("Girilen Kullanıcı Adı Kayıtlı Değildir!");
                return View(model);
            }

            // 2) Admin kullanıcıyı pasif yaptıysa giriş yapamaz
            if (!user.IsActive)
            {
                _notify.Error("Hesabınız pasif durumdadır, yönetici ile iletişime geçiniz!");
                return View(model);
            }

            // 3) Parolayı kontrol et ve oturum cookie'sini oluştur.
            //    Son parametre true: hatalı girişler sayılır, 3 hatada hesap kilitlenir.
            var signInResult = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, true);

            if (signInResult.Succeeded)
            {
                await _logRepository.AddLogAsync(user.Id, "Giriş", user.UserName + " sisteme giriş yaptı.");

                // Önce açılmak istenen sayfa varsa oraya dön (sadece kendi sitemizin adresleri)
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "MyFiles");
            }

            if (signInResult.IsLockedOut)
            {
                _notify.Error("Kullanıcı Girişi " + user.LockoutEnd.Value.ToLocalTime().ToString("HH:mm") + " saatine kadar kısıtlanmıştır!");
                return View(model);
            }

            _notify.Error("Geçersiz Kullanıcı Adı veya Parola. Başarısız Giriş Sayısı: " + await _userManager.GetAccessFailedCountAsync(user) + "/3");
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1) Fotoğraf seçildiyse wwwroot/userPhotos klasörüne kaydet
            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
            {
                var savedPhoto = await SavePhotoAsync(model.PhotoFile);
                if (savedPhoto == null)
                {
                    _notify.Error("Fotoğraf olarak sadece .jpg, .jpeg, .png dosyası yüklenebilir!");
                    return View(model);
                }
                photoUrl = savedPhoto;
            }

            // 2) Kullanıcıyı oluştur. Parola Identity tarafından hash'lenerek kaydedilir.
            var user = new AppUser();
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.FullName = model.FullName;
            user.PhotoUrl = photoUrl;
            user.QuotaMB = 500;
            user.IsActive = true;
            user.Created = DateTime.Now;

            var identityResult = await _userManager.CreateAsync(user, model.Password);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notify.Error(item.Description);
                }
                return View(model);
            }

            // 3) Varsayılan olarak "Uye" rolü ekle
            var roleExist = await _roleManager.RoleExistsAsync("Uye");
            if (!roleExist)
            {
                var role = new AppRole { Name = "Uye" };
                await _roleManager.CreateAsync(role);
            }
            await _userManager.AddToRoleAsync(user, "Uye");

            string logText = user.UserName + " sisteme kayıt oldu.";
            await _logRepository.AddLogAsync(user.Id, "Kayıt", logText);

            // SignalR: admin dashboard'undaki kullanıcı sayısı anında artsın
            var hubModel = new HubModel();
            hubModel.Count = await _userManager.Users.CountAsync();
            hubModel.Action = "Kayıt";
            hubModel.Message = logText;
            hubModel.UserFullName = user.FullName;
            hubModel.Created = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            await _generalHub.Clients.All.SendAsync("onUserAdd", hubModel);
            _notify.Success("Üye Kaydı Yapılmıştır. Oturum Açınız");
            return RedirectToAction("Login");
        }

        // POST: başka bir site gizli bir linkle kullanıcıyı çıkış yaptıramasın diye
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            var model = new ProfileModel();
            model.UserName = user.UserName;
            model.FullName = user.FullName;
            model.Email = user.Email;
            model.PhotoUrl = user.PhotoUrl;
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (!ModelState.IsValid)
            {
                model.UserName = user.UserName;
                model.PhotoUrl = user.PhotoUrl;
                return View(model);
            }

            if (model.PhotoFile != null)
            {
                var savedPhoto = await SavePhotoAsync(model.PhotoFile);
                if (savedPhoto == null)
                {
                    _notify.Error("Fotoğraf olarak sadece .jpg, .jpeg, .png dosyası yüklenebilir!");
                    model.UserName = user.UserName;
                    model.PhotoUrl = user.PhotoUrl;
                    return View(model);
                }
                user.PhotoUrl = savedPhoto;
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    _notify.Error(item.Description);
                }
                model.UserName = user.UserName;
                model.PhotoUrl = user.PhotoUrl;
                return View(model);
            }

            // Ad ve fotoğraf cookie'de tutulduğu için oturum yenilenir
            await _signInManager.RefreshSignInAsync(user);
            _notify.Success("Profil Bilgileri Güncellendi.");
            return RedirectToAction("Profile");
        }

        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    _notify.Error(item.Description);
                }
                return View(model);
            }

            // Parola değişince SecurityStamp değişir, oturumu yeniliyoruz ki kullanıcı atılmasın
            await _signInManager.RefreshSignInAsync(user);
            await _logRepository.AddLogAsync(user.Id, "Parola", user.UserName + " parolasını değiştirdi.");
            _notify.Success("Parolanız Değiştirildi.");
            return RedirectToAction("Profile");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id;
            if (requestId == null)
            {
                requestId = HttpContext.TraceIdentifier;
            }
            return View(new ErrorViewModel { RequestId = requestId });
        }

        // Profil fotoğrafını kaydeder, dosya adını döndürür. Resim değilse null döner.
        private async Task<string?> SavePhotoAsync(IFormFile photoFile)
        {
            var extension = Path.GetExtension(photoFile.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                return null;
            }

            var fileName = Guid.NewGuid().ToString() + extension;
            var folder = Path.Combine(_env.WebRootPath, "userPhotos");
            Directory.CreateDirectory(folder);

            using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            {
                await photoFile.CopyToAsync(stream);
            }
            return fileName;
        }
    }
}
