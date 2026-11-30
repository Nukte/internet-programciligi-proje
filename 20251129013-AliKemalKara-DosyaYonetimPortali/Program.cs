using _20251129013_AliKemalKara_DosyaYonetimPortali.Data;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

// Uygulamanın başlangıç noktası.
// 1. bölüm: servisleri kaydet (Dependency Injection)
// 2. bölüm: istek hattını (middleware) ve rotaları ayarla, uygulamayı başlat
var builder = WebApplication.CreateBuilder(args);

// ---------------- 1. SERVİSLER ----------------

// MVC: controller + view desteği
builder.Services.AddControllersWithViews();

// Veritabanı: AppDbContext, SQL Server'a appsettings.json'daki "Default" bağlantı cümlesiyle bağlanır
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

// Repository: biri IRepository<X> isterse ona Repository<X> verilir. Scoped = her HTTP isteği için bir tane.
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// AutoMapper: projedeki Profile sınıflarını (Mapping/MapProfile.cs) bulup dönüşüm kurallarını yükler
builder.Services.AddAutoMapper(cfg => { }, typeof(Program).Assembly);

// AJAX isteklerinde anti-forgery token, "RequestVerificationToken" adlı header ile gönderilir
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

// Cookie bazlı oturum açma
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Hesap/Giris";                    // Giriş yapmamış kullanıcı buraya yönlendirilir
        options.LogoutPath = "/Hesap/Cikis";
        options.AccessDeniedPath = "/Hesap/ErisimEngellendi";  // Yetkisi olmayan kullanıcı buraya yönlendirilir
        options.Cookie.Name = "DosyaPortali.Auth";
        options.Cookie.HttpOnly = true;                        // JavaScript cookie'yi okuyamaz (güvenlik)
        options.ExpireTimeSpan = TimeSpan.FromHours(2);        // Oturum süresi 2 saat
        options.SlidingExpiration = true;                      // Kullanıcı işlem yaptıkça süre uzar

        // Her istekte çalışır: yönetici kullanıcıyı pasif yaptıysa veya sildiyse oturumu hemen düşür
        options.Events.OnValidatePrincipal = async context =>
        {
            var kullaniciRepo = context.HttpContext.RequestServices.GetRequiredService<IRepository<Kullanici>>();

            // Cookie'deki kullanıcı Id'sini oku
            var idYazisi = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

            Kullanici? kullanici = null;
            if (int.TryParse(idYazisi, out var kullaniciId))
            {
                kullanici = await kullaniciRepo.GetByIdAsync(kullaniciId);
            }

            // Kullanıcı artık yoksa veya pasifse oturumu kapat
            if (kullanici == null || !kullanici.AktifMi)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

// Açılışta bekleyen migration'ları uygula ve ilk admin/demo kullanıcılarını ekle
await DbSeeder.SeedAsync(app.Services);

// ---------------- 2. İSTEK HATTI (MIDDLEWARE) ----------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();      // wwwroot içindeki css, js, resim dosyaları

app.UseRouting();

// Sıra önemli: önce "kim bu?" (Authentication), sonra "buraya girebilir mi?" (Authorization)
app.UseAuthentication();
app.UseAuthorization();

// Admin area rotası: /Admin/Kullanicilar/Index gibi adresler
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Varsayılan rota: /Hesap/Giris, /Dosyalar/Index gibi adresler
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
