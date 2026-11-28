using _20251129013_AliKemalKara_DosyaYonetimPortali.Data;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// AJAX isteklerinde anti-forgery token header ile gönderilir
builder.Services.AddAntiforgery(o => o.HeaderName = "RequestVerificationToken");

// Cookie bazlı oturum açma
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Hesap/Giris";
        o.LogoutPath = "/Hesap/Cikis";
        o.AccessDeniedPath = "/Hesap/ErisimEngellendi";
        o.Cookie.Name = "DosyaPortali.Auth";
        o.Cookie.HttpOnly = true;
        o.ExpireTimeSpan = TimeSpan.FromHours(2);
        o.SlidingExpiration = true;
        // Yönetici kullanıcıyı pasif yaptığında veya sildiğinde oturumu hemen düşür
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var kullaniciRepo = ctx.HttpContext.RequestServices.GetRequiredService<IRepository<Kullanici>>();
            var idYazisi = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

            Kullanici? kullanici = null;
            if (int.TryParse(idYazisi, out var kullaniciId))
            {
                kullanici = await kullaniciRepo.GetByIdAsync(kullaniciId);
            }

            if (kullanici == null || !kullanici.AktifMi)
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

await DbSeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
