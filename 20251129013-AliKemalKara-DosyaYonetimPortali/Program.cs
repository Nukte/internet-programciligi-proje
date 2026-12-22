using System.Reflection;
using AspNetCoreHero.ToastNotification;
using AspNetCoreHero.ToastNotification.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FilePortal.Helpers;
using FilePortal.Hubs;
using FilePortal.Localisation;
using FilePortal.Models;
using FilePortal.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Repository'ler: her HTTP isteği için bir tane oluşturulur (Scoped)
builder.Services.AddScoped(typeof(GenericRepository<>));
builder.Services.AddScoped<FolderRepository>();
builder.Services.AddScoped<FileRepository>();
builder.Services.AddScoped<ShareRepository>();
builder.Services.AddScoped<ActivityLogRepository>();

builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("sqlCon"));
});

builder.Services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());

// Notyf: sağ altta çıkan bildirimler (_notify.Success("..."))
builder.Services.AddNotyf(config =>
{
    config.DurationInSeconds = 5;
    config.IsDismissable = true;
    config.Position = NotyfPosition.BottomRight;
});

// SignalR: admin dashboard'u canlı güncellemek için
builder.Services.AddSignalR();

// AJAX isteklerinde anti-forgery token header'dan okunur
builder.Services.AddAntiforgery(opt =>
{
    opt.HeaderName = "RequestVerificationToken";
});

// Identity: kullanıcı, rol, parola ve kilitleme ayarları
builder.Services.AddIdentity<AppUser, AppRole>(options =>
{
    options.User.RequireUniqueEmail = true;

    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = true;

    // 3 hatalı girişte hesap 3 dakika kilitlenir
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(3);
    options.Lockout.MaxFailedAccessAttempts = 3;
})
.AddDefaultTokenProviders()
.AddErrorDescriber<ErrorDescription>()
.AddEntityFrameworkStores<AppDbContext>()
.AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>();

// Admin bir kullanıcıyı pasif yapınca SecurityStamp değişir; bu ayarla her istekte kontrol edilir
// ve pasif kullanıcının oturumu hemen kapanır.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
});

// Identity'nin oturum cookie'si
builder.Services.ConfigureApplicationCookie(opt =>
{
    var cookieBuilder = new CookieBuilder
    {
        Name = "FilePortalCookie"
    };
    opt.LoginPath = new PathString("/Home/Login");
    opt.LogoutPath = new PathString("/Home/Logout");
    opt.AccessDeniedPath = new PathString("/Home/AccessDenied");
    opt.Cookie = cookieBuilder;
    opt.ExpireTimeSpan = TimeSpan.FromDays(15);
    opt.SlidingExpiration = true;
});

var app = builder.Build();

// Veritabanını oluştur/güncelle, roller ve ilk kullanıcıları ekle
await SeedData.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseNotyf();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// SignalR hub adresi: dashboard'daki JavaScript buraya bağlanır
app.MapHub<GeneralHub>("/general-hub");

app.Run();
