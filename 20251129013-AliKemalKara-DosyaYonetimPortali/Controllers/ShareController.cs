using AutoMapper;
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
    // Admin panelinde paylaşım linkleri
    [Authorize(Roles = "Admin")]
    public class ShareController : Controller
    {
        private readonly ShareRepository _shareRepository;
        private readonly ActivityLogRepository _logRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IHubContext<GeneralHub> _generalHub;
        ResultModel _result = new ResultModel();

        public ShareController(ShareRepository shareRepository, ActivityLogRepository logRepository, UserManager<AppUser> userManager, IMapper mapper,
            IHubContext<GeneralHub> generalHub)
        {
            _generalHub = generalHub;
            _shareRepository = shareRepository;
            _logRepository = logRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        // SignalR: dashboard'a aktif paylaşım sayısını ve yapılan işlemi gönderir
        private async Task SendShareInfoAsync(string eventName, string action, string message)
        {
            var model = new HubModel();
            model.Count = await _shareRepository.Where(s => s.IsActive).CountAsync();
            model.Action = action;
            model.Message = message;
            model.UserFullName = User.FindFirst("FullName")?.Value;
            model.Created = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            await _generalHub.Clients.All.SendAsync(eventName, model);
        }

        public async Task<IActionResult> Index()
        {
            // ThenInclude: paylaşımın dosyasını, dosyanın da sahibini getir
            var shares = await _shareRepository.Where(s => true)
                .Include(s => s.FileItem)
                .ThenInclude(f => f.User)
                .OrderByDescending(s => s.Created)
                .ToListAsync();
            var shareModels = _mapper.Map<List<ShareModel>>(shares);
            return View(shareModels);
        }

        // AJAX: paylaşımı iptal eder veya tekrar aktif eder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var share = await _shareRepository.GetByIdAsync(id);
            if (share == null)
            {
                _result.Status = false;
                _result.Message = "Paylaşım bulunamadı.";
                return Json(_result);
            }

            share.IsActive = !share.IsActive;
            share.Updated = DateTime.Now;
            await _shareRepository.UpdateAsync(share);

            string statusText;
            if (share.IsActive)
            {
                statusText = "aktif edildi";
            }
            else
            {
                statusText = "iptal edildi";
            }
            string logText = "#" + id + " numaralı paylaşım " + statusText + ".";
            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Paylaşım Durumu", logText);
            await SendShareInfoAsync("onShareUpdate", "Paylaşım Durumu", logText);

            _result.Status = true;
            _result.Message = "Paylaşım " + statusText + ".";
            _result.Data = share.IsActive;
            return Json(_result);
        }

        // AJAX: paylaşımı siler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var share = await _shareRepository.GetByIdAsync(id);
            if (share == null)
            {
                _result.Status = false;
                _result.Message = "Paylaşım bulunamadı.";
                return Json(_result);
            }

            await _shareRepository.DeleteAsync(id);
            string logText = "#" + id + " numaralı paylaşım silindi.";
            await _logRepository.AddLogAsync(_userManager.GetUserId(User), "Paylaşım Silme", logText);
            await SendShareInfoAsync("onShareDelete", "Paylaşım Silme", logText);

            _result.Status = true;
            _result.Message = "Paylaşım silindi.";
            return Json(_result);
        }
    }
}
