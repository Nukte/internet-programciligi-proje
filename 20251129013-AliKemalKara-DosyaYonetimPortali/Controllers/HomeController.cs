using _20251129013_AliKemalKara_DosyaYonetimPortali.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Controllers
{
    // Genel sayfalar: ana sayfa, gizlilik ve hata sayfası (giriş gerektirmez).
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Ana sayfayı gösterir (Views/Home/Index.cshtml)
        public IActionResult Index()
        {
            return View();
        }

        // Gizlilik sayfasını gösterir (Views/Home/Privacy.cshtml)
        public IActionResult Privacy()
        {
            return View();
        }

        // Beklenmeyen bir hata olduğunda hata sayfasını, isteğin takip numarasıyla gösterir
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Mevcut işlemin Id'si varsa onu, yoksa isteğin kendi takip numarasını kullan
            string? istekId = Activity.Current?.Id;
            if (istekId == null)
            {
                istekId = HttpContext.TraceIdentifier;
            }
            return View(new ErrorViewModel { RequestId = istekId });
        }
    }
}
