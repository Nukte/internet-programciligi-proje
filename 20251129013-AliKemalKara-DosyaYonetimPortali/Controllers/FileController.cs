using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using FilePortal.Helpers;
using FilePortal.Hubs;
using FilePortal.Models;
using FilePortal.Repositories;
using FilePortal.ViewModels;

namespace FilePortal.Controllers
{
    // Admin panelinde bütün kullanıcıların dosyaları
    [Authorize(Roles = "Admin")]
    public class FileController : Controller
    {
        private readonly FileRepository _fileRepository;
        private readonly ActivityLogRepository _logRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<GeneralHub> _generalHub;
        ResultModel _result = new ResultModel();

        public FileController(FileRepository fileRepository, ActivityLogRepository logRepository, UserManager<AppUser> userManager,
            IMapper mapper, IWebHostEnvironment env, IHubContext<GeneralHub> generalHub)
        {
            _generalHub = generalHub;
            _fileRepository = fileRepository;
            _logRepository = logRepository;
            _userManager = userManager;
            _mapper = mapper;
            _env = env;
        }

        // q: dosya adında arama, userId: kullanıcı filtresi, status: "active" / "trash" / "all"
        public async Task<IActionResult> Index(string? q, string? userId, string status = "active")
        {
            var query = _fileRepository.Where(f => true);

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(f => f.OriginalName.Contains(q));
            }
            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(f => f.UserId == userId);
            }
            if (status == "active")
            {
                query = query.Where(f => f.IsActive);
            }
            else if (status == "trash")
            {
                query = query.Where(f => !f.IsActive);
            }

            // Filtreler veritabanında çalışır; Include ile kullanıcı ve klasör adı da gelir
            var files = await query
                .Include(f => f.User)
                .Include(f => f.Folder)
                .OrderByDescending(f => f.Created)
                .ToListAsync();
            var fileModels = _mapper.Map<List<FileModel>>(files);

            // Kullanıcı açılır listesi
            var users = await _userManager.Users.OrderBy(u => u.FullName).ToListAsync();
            ViewBag.Users = users.Select(u => new SelectListItem
            {
                Text = u.FullName,
                Value = u.Id
            }).ToList();
            ViewBag.Q = q;
            ViewBag.UserId = userId;
            ViewBag.Status = status;
            return View(fileModels);
        }

        // AJAX: dosyayı veritabanından ve diskten kalıcı olarak siler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var fileItem = await _fileRepository.GetByIdAsync(id);
            if (fileItem == null)
            {
                _result.Status = false;
                _result.Message = "Dosya bulunamadı.";
                return Json(_result);
            }

            await _fileRepository.DeleteAsync(id);
            FileHelper.DeleteFromDisk(_env, fileItem.StoredName);
            string logText = "'" + fileItem.OriginalName + "' dosyası yönetici tarafından silindi.";
            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Admin Dosya Silme", logText);

            // SignalR: dashboard'daki dosya sayısını ve toplam alanı güncelle
            var hubModel = new HubModel();
            hubModel.Count = await _fileRepository.Where(f => f.IsActive).CountAsync();
            hubModel.TotalSize = FileHelper.FormatSize(await _fileRepository.Where(f => true).SumAsync(f => f.Size));
            hubModel.Action = "Admin Dosya Silme";
            hubModel.Message = logText;
            hubModel.UserFullName = User.FindFirst("FullName")?.Value;
            hubModel.Created = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            await _generalHub.Clients.All.SendAsync("onFileDelete", hubModel);

            _result.Status = true;
            _result.Message = "Dosya kalıcı olarak silindi.";
            return Json(_result);
        }
    }
}
