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
    // Yönetim paneli ana sayfası (dashboard). Sadece Admin rolü girebilir.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly FileRepository _fileRepository;
        private readonly FolderRepository _folderRepository;
        private readonly ShareRepository _shareRepository;
        private readonly ActivityLogRepository _logRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public AdminController(FileRepository fileRepository, FolderRepository folderRepository, ShareRepository shareRepository,
            ActivityLogRepository logRepository, UserManager<AppUser> userManager, IMapper mapper)
        {
            _fileRepository = fileRepository;
            _folderRepository = folderRepository;
            _shareRepository = shareRepository;
            _logRepository = logRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardModel();
            model.UserCount = await _userManager.Users.CountAsync();
            model.ActiveUserCount = await _userManager.Users.Where(u => u.IsActive).CountAsync();
            model.FileCount = await _fileRepository.Where(f => f.IsActive).CountAsync();
            model.TrashFileCount = await _fileRepository.Where(f => !f.IsActive).CountAsync();
            model.FolderCount = await _folderRepository.Where(f => true).CountAsync();
            model.ActiveShareCount = await _shareRepository.Where(s => s.IsActive).CountAsync();
            model.TotalSize = await _fileRepository.Where(f => true).SumAsync(f => f.Size);

            // Son yüklenen 5 dosya ve son 8 işlem (Include ile kullanıcı bilgisi de gelir)
            var lastFiles = await _fileRepository.Where(f => true)
                .Include(f => f.User)
                .OrderByDescending(f => f.Created)
                .Take(5)
                .ToListAsync();
            var lastLogs = await _logRepository.Where(l => true)
                .Include(l => l.User)
                .OrderByDescending(l => l.Created)
                .Take(8)
                .ToListAsync();

            model.LastFiles = _mapper.Map<List<FileModel>>(lastFiles);
            model.LastLogs = _mapper.Map<List<ActivityLogModel>>(lastLogs);
            return View(model);
        }
    }
}
