using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    // Admin alanındaki tüm controller'lar bu sınıftan türer; sadece Admin rolü erişebilir
    [Area("Admin")]
    [Authorize(Roles = Roller.Admin)]
    public abstract class AdminBaseController : Controller
    {
    }
}
