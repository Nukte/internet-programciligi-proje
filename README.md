# Dosya Yönetim Portalı

İnternet Programcılığı I dersi proje ödevi. Ali Kemal Kara, 20251129013.

ASP.NET Core 8 MVC ile geliştirilmiş, Google Drive / Dropbox benzeri bir dosya yönetim portalı.

## Kullanılan Teknolojiler

- ASP.NET Core 8 MVC (Visual Studio 2022+)
- Entity Framework Core 8, **Code-First**, SQL Server (LocalDB)
- **ASP.NET Core Identity**: kullanıcı, rol, parola hash'leme, 3 hatalı girişte kilitleme
- **Repository deseni**: `GenericRepository<T>` ve her tablo için ayrı repository (`FileRepository`, `FolderRepository`, `ShareRepository`, `ActivityLogRepository`)
- **AutoMapper**: entity ve ViewModel dönüşümleri (`Mapping/MapProfile.cs`)
- **SignalR**: admin dashboard'unun canlı güncellenmesi
- **Notyf** (AspNetCoreHero.ToastNotification) bildirimleri
- Bootstrap 5, Bootstrap Icons, jQuery **AJAX**

## Özellikler

**Kullanıcı arayüzü**
- Kullanıcı adıyla giriş, fotoğraflı kayıt, çıkış
- Profil düzenleme (ad, e-posta, fotoğraf) ve parola değiştirme
- İç içe klasörler, dosya yükleme (uzantı, 20 MB boyut ve kullanıcı kotası kontrolü), indirme
- Çöp kutusu (geri alma, kalıcı silme)
- 7 gün geçerli paylaşım linki (giriş yapmadan indirilebilir)

**Yönetim paneli (`/Admin`, sadece Admin rolü)**
- Dashboard: istatistikler, son dosyalar, son işlemler. **SignalR** ile sayfa yenilenmeden güncellenir.
- Kullanıcı yönetimi: ekleme, düzenleme, kota ayarı, aktif/pasif yapma, silme
- **Rol yönetimi**: rol ekleme, adını değiştirme, silme ve kullanıcılara rol atama
- Tüm dosyalar: arama, kullanıcı ve durum filtresi, indirme, kalıcı silme
- Paylaşım linklerini iptal etme / silme
- İşlem geçmişi (log)

**AJAX kullanılan bölümler:** kullanıcı aktif/pasif ve silme, rol silme, admin dosya silme, paylaşım iptal/silme, kullanıcının dosyayı çöpe taşıması, kalıcı silme ve paylaşım linki oluşturma.

**SignalR olayları** (`Hubs/GeneralHub.cs`, adres `/general-hub`):

| Olay | Ne zaman gönderilir |
|---|---|
| `onFileAdd` / `onFileUpdate` / `onFileDelete` | Dosya yükleme / çöpe atma, geri alma / kalıcı silme |
| `onUserAdd` / `onUserDelete` | Kayıt olma, admin kullanıcı ekleme / kullanıcı silme |
| `onShareAdd` / `onShareUpdate` / `onShareDelete` | Paylaşım oluşturma / iptal etme / silme |

## Veritabanı

| Tablo | Açıklama |
|---|---|
| AspNetUsers, AspNetRoles, AspNetUserRoles ... | Identity tabloları (`AppUser`: ad soyad, fotoğraf, kota, aktiflik) |
| Folders | Kendine referanslı (`ParentFolderId`) klasör ağacı |
| Files | Dosya bilgileri; fiziksel dosya `Uploads/` klasöründe Guid adla tutulur. `IsActive = false` çöp kutusu demektir |
| Shares | Token'lı paylaşım linkleri, bitiş tarihi, indirme sayısı |
| ActivityLogs | Kullanıcı işlemlerinin geçmişi |

Bütün tablolar `BaseEntity`'den (Id, IsActive, Created, Updated) türer.

## Kurulum

1. Projeyi Visual Studio ile açın (`.sln`).
2. `appsettings.json` içindeki `sqlCon` bağlantısı (varsayılan: `(localdb)\MSSQLLocalDB`, veritabanı `FilePortalDb`) gerekirse değiştirilir.
3. Çalıştırın. Uygulama açılışta migration'ları otomatik uygular, rolleri ve varsayılan kullanıcıları ekler.
   (Elle uygulamak için: Package Manager Console → `Update-Database`)

| Rol | Kullanıcı Adı | Parola |
|---|---|---|
| Admin | admin | Admin123! |
| Uye | demo | Demo123! |

## Proje Yapısı

```
Controllers/     Home (giriş, kayıt, profil), MyFiles (kullanıcı dosyaları),
                 Admin, User, Role, File, Share, Log (yönetim paneli)
Hubs/            GeneralHub (SignalR)
Models/          Entity'ler, AppDbContext, SeedData
ViewModels/      Form ve sayfa modelleri (UserModel, FileModel, ResultModel ...)
Repositories/    GenericRepository ve tablo repository'leri
Mapping/         AutoMapper MapProfile
Localisation/    Identity hata mesajlarının Türkçesi
Helpers/         Dosya yardımcıları, Identity claim fabrikası
Migrations/      EF Core Code-First migration'ları
Views/Shared/    _Layout (kullanıcı) ve _LayoutAdmin (yönetim paneli)
```
