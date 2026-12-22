using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilePortal.Models;
using FilePortal.Repositories;
using FilePortal.ViewModels;

namespace FilePortal.Controllers
{
    // Admin panelinde rol yönetimi. Roller Identity'nin RoleManager'ı ile yönetilir.
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ActivityLogRepository _logRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        ResultModel _result = new ResultModel();

        // Sistem bu iki role göre çalıştığı için silinmesine ve adının değişmesine izin verilmez
        private readonly string[] _systemRoles = { "Admin", "Uye" };

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager, ActivityLogRepository logRepository, IMapper mapper, INotyfService notify)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _signInManager = signInManager;
            _logRepository = logRepository;
            _mapper = mapper;
            _notify = notify;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            var roleModels = _mapper.Map<List<RoleModel>>(roles);

            // Her rol için o roldeki kullanıcı sayısını bul
            foreach (var roleModel in roleModels)
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(roleModel.Name);
                roleModel.UserCount = usersInRole.Count;
            }
            return View(roleModels);
        }

        public IActionResult Add()
        {
            return View(new RoleModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var role = new AppRole();
            role.Name = model.Name;
            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    _notify.Error(item.Description);
                }
                return View(model);
            }

            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Rol Ekleme", role.Name + " rolü eklendi.");
            _notify.Success("Rol Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            if (_systemRoles.Contains(role.Name))
            {
                _notify.Error("Sistem rollerinin adı değiştirilemez!");
                return RedirectToAction("Index");
            }
            var model = _mapper.Map<RoleModel>(role);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var role = await _roleManager.FindByIdAsync(model.Id);
            if (role == null)
            {
                return NotFound();
            }
            if (_systemRoles.Contains(role.Name))
            {
                _notify.Error("Sistem rollerinin adı değiştirilemez!");
                return RedirectToAction("Index");
            }

            string oldName = role.Name;
            role.Name = model.Name;
            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    _notify.Error(item.Description);
                }
                return View(model);
            }

            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Rol Güncelleme", oldName + " rolünün adı " + role.Name + " yapıldı.");
            _notify.Success("Rol Güncellendi.");
            return RedirectToAction("Index");
        }

        // AJAX: rolü siler. İçinde kullanıcı olan rol silinmez.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                _result.Status = false;
                _result.Message = "Rol bulunamadı.";
                return Json(_result);
            }
            if (_systemRoles.Contains(role.Name))
            {
                _result.Status = false;
                _result.Message = "Sistem rolleri silinemez.";
                return Json(_result);
            }
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
            if (usersInRole.Count > 0)
            {
                _result.Status = false;
                _result.Message = "Bu rolde " + usersInRole.Count + " kullanıcı var, önce rolden çıkarın.";
                return Json(_result);
            }

            await _roleManager.DeleteAsync(role);
            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Rol Silme", role.Name + " rolü silindi.");
            _result.Status = true;
            _result.Message = "Rol silindi.";
            return Json(_result);
        }

        // Bir kullanıcının rollerini gösterir: bütün roller listelenir, kullanıcıda olanlar işaretli gelir
        public async Task<IActionResult> UserRoles(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new UserRolesModel();
            model.UserId = user.Id;
            model.UserName = user.UserName;
            model.FullName = user.FullName;

            var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            foreach (var role in roles)
            {
                var item = new RoleCheckModel();
                item.RoleName = role.Name;
                item.IsSelected = await _userManager.IsInRoleAsync(user, role.Name);
                model.Roles.Add(item);
            }
            return View(model);
        }

        // Formda işaretlenen rolleri kullanıcıya ekler, işareti kaldırılanlardan çıkarır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserRoles(UserRolesModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                return NotFound();
            }

            // Admin kendi Admin rolünü kaldırırsa panele bir daha giremez, buna izin verme
            bool isMe = user.Id == _userManager.GetUserId(User);
            foreach (var item in model.Roles)
            {
                if (isMe && item.RoleName == "Admin" && !item.IsSelected)
                {
                    _notify.Error("Kendi Admin rolünüzü kaldıramazsınız!");
                    return RedirectToAction("UserRoles", new { id = user.Id });
                }
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            foreach (var item in model.Roles)
            {
                bool hasRole = currentRoles.Contains(item.RoleName);
                if (item.IsSelected && !hasRole)
                {
                    await _userManager.AddToRoleAsync(user, item.RoleName);
                }
                if (!item.IsSelected && hasRole)
                {
                    await _userManager.RemoveFromRoleAsync(user, item.RoleName);
                }
            }

            // Rolleri değişen kullanıcının oturumu yenilensin ki yeni yetkileri hemen geçerli olsun
            await _userManager.UpdateSecurityStampAsync(user);
            if (isMe)
            {
                // Kendi rollerimizi değiştirdiysek çerezimizi yenile, yoksa oturumumuz da düşer
                await _signInManager.RefreshSignInAsync(user);
            }

            var newRoles = await _userManager.GetRolesAsync(user);
            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Rol Atama", user.UserName + " kullanıcısının rolleri: " + string.Join(", ", newRoles));
            _notify.Success("Kullanıcı rolleri güncellendi.");
            return RedirectToAction("Index", "User");
        }
    }
}
