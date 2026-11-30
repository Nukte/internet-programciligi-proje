using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Areas.Admin.Controllers
{
    // Admin panelindeki tüm controller'ların ortak atası.
    // [Area("Admin")] → adresler /Admin/... ile başlar.
    // [Authorize(Roles = Admin)] → bu sınıftan türeyen her sayfaya sadece Admin rolündeki kullanıcı girebilir.
    // Böylece her controller'a tek tek [Authorize] yazmak gerekmez.
    [Area("Admin")]
    [Authorize(Roles = Roller.Admin)]
    public abstract class AdminBaseController : Controller
    {
    }
}
