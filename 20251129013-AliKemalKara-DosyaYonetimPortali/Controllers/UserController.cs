using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilePortal.Helpers;
using FilePortal.Models;
using FilePortal.Repositories;
using FilePortal.ViewModels;

namespace FilePortal.Controllers
{
    // Admin panelinde kullanıcı yönetimi. Kullanıcılar Identity'nin UserManager'ı ile yönetilir.
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly FileRepository _fileRepository;
        private readonly ActivityLogRepository _logRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly IWebHostEnvironment _env;
        ResultModel _result = new ResultModel();

        public UserController(UserManager<AppUser> userManager, FileRepository fileRepository, ActivityLogRepository logRepository,
            IMapper mapper, INotyfService notify, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _fileRepository = fileRepository;
            _logRepository = logRepository;
            _mapper = mapper;
            _notify = notify;
            _env = env;
        }

        public async Task<IActionResult> Index(string? q)
        {
            // 1) Arama kutusu doluysa ad, kullanıcı adı veya e-postada ara
            var query = _userManager.Users;
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(u => u.FullName.Contains(q) || u.UserName.Contains(q) || u.Email.Contains(q));
            }
            var users = await query.OrderBy(u => u.FullName).ToListAsync();

            // 2) Her kullanıcı için rolleri, dosya sayısını ve kullandığı alanı ekle
            var userModels = _mapper.Map<List<UserModel>>(users);
            foreach (var userModel in userModels)
            {
                var user = users.First(u => u.Id == userModel.Id);
                var roles = await _userManager.GetRolesAsync(user);
                userModel.Roles = string.Join(", ", roles);
                userModel.FileCount = await _fileRepository.Where(f => f.UserId == user.Id).CountAsync();
                userModel.UsedSize = await _fileRepository.GetUsedSizeAsync(user.Id);
            }

            ViewBag.Q = q;
            return View(userModels);
        }

        public IActionResult Add()
        {
            var model = new UserModel();
            model.QuotaMB = 500;
            model.IsActive = true;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserModel model)
        {
            if (string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError("Password", "Parola Giriniz!");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // AutoMapper formdaki alanları AppUser'a kopyalar (Id, parola hash'i ve fotoğraf hariç)
            var user = _mapper.Map<AppUser>(model);
            user.PhotoUrl = "no-img.png";
            user.Created = DateTime.Now;

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    _notify.Error(item.Description);
                }
                return View(model);
            }
            await _userManager.AddToRoleAsync(user, "Uye");

            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Kullanıcı Ekleme", user.UserName + " kullanıcısı eklendi.");
            _notify.Success("Kullanıcı Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            var model = _mapper.Map<UserModel>(user);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return NotFound();
            }

            // Admin kendi hesabını pasif yapamasın
            if (user.Id == _userManager.GetUserId(User) && !model.IsActive)
            {
                _notify.Error("Kendi hesabınızı pasif yapamazsınız!");
                return View(model);
            }

            // Formdaki alanları mevcut kullanıcıya kopyala (Id, parola hash'i, fotoğraf korunur)
            _mapper.Map(model, user);
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    _notify.Error(item.Description);
                }
                return View(model);
            }

            // Parola alanı doluysa parolayı sıfırla
            if (!string.IsNullOrEmpty(model.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, token, model.Password);
                if (!passwordResult.Succeeded)
                {
                    foreach (var item in passwordResult.Errors)
                    {
                        _notify.Error(item.Description);
                    }
                    return View(model);
                }
            }

            // Pasif yapıldıysa SecurityStamp değişsin ki açık oturumu hemen kapansın
            if (!user.IsActive)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }

            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Kullanıcı Güncelleme", user.UserName + " kullanıcısı güncellendi.");
            _notify.Success("Kullanıcı Güncellendi.");
            return RedirectToAction("Index");
        }

        // AJAX: kullanıcıyı aktif/pasif yapar, sayfa yenilenmez
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                _result.Status = false;
                _result.Message = "Kullanıcı bulunamadı.";
                return Json(_result);
            }
            if (user.Id == _userManager.GetUserId(User))
            {
                _result.Status = false;
                _result.Message = "Kendi hesabınızı pasif yapamazsınız.";
                return Json(_result);
            }

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);

            string statusText;
            if (user.IsActive)
            {
                statusText = "aktif";
            }
            else
            {
                statusText = "pasif";
                // Kullanıcı o an giriş yapmışsa bir sonraki isteğinde oturumu kapanır
                await _userManager.UpdateSecurityStampAsync(user);
            }

            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Kullanıcı Durumu", user.UserName + " kullanıcısı " + statusText + " yapıldı.");

            _result.Status = true;
            _result.Message = user.FullName + " " + statusText + " yapıldı.";
            _result.Data = user.IsActive;
            return Json(_result);
        }

        // AJAX: kullanıcıyı, dosyalarını ve klasörlerini siler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                _result.Status = false;
                _result.Message = "Kullanıcı bulunamadı.";
                return Json(_result);
            }
            if (user.Id == _userManager.GetUserId(User))
            {
                _result.Status = false;
                _result.Message = "Kendi hesabınızı silemezsiniz.";
                return Json(_result);
            }

            // 1) Diskteki dosyaları sil (veritabanı kayıtları kullanıcıyla birlikte cascade ile silinir)
            var files = await _fileRepository.Where(f => f.UserId == id).ToListAsync();
            foreach (var file in files)
            {
                FileHelper.DeleteFromDisk(_env, file.StoredName);
            }

            // 2) Kullanıcıyı sil
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                _result.Status = false;
                _result.Message = "Kullanıcı silinemedi.";
                return Json(_result);
            }

            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Kullanıcı Silme", user.UserName + " kullanıcısı silindi.");
            _result.Status = true;
            _result.Message = "Kullanıcı silindi.";
            return Json(_result);
        }
    }
}
