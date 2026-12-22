using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilePortal.Repositories;
using FilePortal.ViewModels;

namespace FilePortal.Controllers
{
    // Admin panelinde işlem geçmişi
    [Authorize(Roles = "Admin")]
    public class LogController : Controller
    {
        private readonly ActivityLogRepository _logRepository;
        private readonly IMapper _mapper;

        public LogController(ActivityLogRepository logRepository, IMapper mapper)
        {
            _logRepository = logRepository;
            _mapper = mapper;
        }

        // Son 200 kayıt gösterilir; q doluysa işlem adı veya açıklamada aranır
        public async Task<IActionResult> Index(string? q)
        {
            var query = _logRepository.Where(l => true);
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(l => l.Action.Contains(q) || l.Description.Contains(q));
            }

            var logs = await query
                .Include(l => l.User)
                .OrderByDescending(l => l.Created)
                .Take(200)
                .ToListAsync();
            var logModels = _mapper.Map<List<ActivityLogModel>>(logs);

            ViewBag.Q = q;
            return View(logModels);
        }
    }
}
