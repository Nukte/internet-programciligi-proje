# Dosya Yönetim Portalı

İnternet Programcılığı I dersi proje ödevi. Ali Kemal Kara, 20251129013.

ASP.NET Core 8 MVC ile geliştirilmiş, Google Drive / Dropbox benzeri bir dosya yönetim portalı.

## Kullanılan Teknolojiler

- ASP.NET Core 8 MVC (Visual Studio 2022+)
- Entity Framework Core 8, **Code-First**, SQL Server (LocalDB)
- **Repository deseni** (`IRepository<T>` / `Repository<T>`)
- **Cookie bazlı** kimlik doğrulama ve rol bazlı yetkilendirme (`Admin`, `Uye`)
- Bootstrap 5, Bootstrap Icons, jQuery **AJAX**

## Özellikler

**Kullanıcı arayüzü**
- Kayıt ol / giriş yap / çıkış
- İç içe klasörler, dosya yükleme (uzantı, 20 MB boyut ve kullanıcı kotası kontrolü), indirme
- Çöp kutusu (geri alma, kalıcı silme)
- 7 gün geçerli paylaşım linki (giriş yapmadan indirilebilir)

**Yönetim paneli (`/Admin`)**
- Dashboard: istatistikler, son dosyalar, son işlemler
- Kullanıcı yönetimi: ekleme, düzenleme, rol ve kota ayarı, aktif/pasif yapma, silme
- Tüm dosyalar: arama, kullanıcı ve durum filtresi, indirme, kalıcı silme
- Paylaşım linklerini iptal etme / silme
- İşlem geçmişi (log)

**AJAX kullanılan bölümler:** kullanıcı aktif/pasif ve silme, admin dosya silme, paylaşım iptal/silme, kullanıcının dosyayı çöpe taşıması, kalıcı silme ve paylaşım linki oluşturma.

## Veritabanı

| Tablo | Açıklama |
|---|---|
| Kullanicilar | Ad soyad, e-posta, şifre hash, rol, kota, aktiflik |
| Klasorler | Kendine referanslı (UstKlasorId) klasör ağacı |
| Dosyalar | Dosya bilgileri; fiziksel dosya `Uploads/` klasöründe Guid adla tutulur |
| Paylasimlar | Token'lı paylaşım linkleri, bitiş tarihi, indirme sayısı |
| IslemLoglari | Kullanıcı işlemlerinin geçmişi |

## Kurulum

1. Projeyi Visual Studio ile açın (`.sln`).
2. `appsettings.json` içindeki bağlantı (varsayılan: `(localdb)\MSSQLLocalDB`) gerekirse değiştirilir.
3. Çalıştırın. Uygulama açılışta migration'ları otomatik uygular ve varsayılan kullanıcıları ekler.
   (Elle uygulamak için: Package Manager Console → `Update-Database`)

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | admin@portal.com | Admin123! |
| Üye | demo@portal.com | Demo123! |

## Proje Yapısı

```
Areas/Admin/        Yönetim paneli (controller'lar, view'lar, _AdminLayout)
Controllers/        Home, Hesap (giriş/kayıt), Dosyalar (kullanıcı dosya işlemleri)
Data/               AppDbContext, DbSeeder
Migrations/         EF Core Code-First migration'ları
Models/Entities/    Veritabanı entity'leri
Models/ViewModels/  Form ve sayfa modelleri
Repositories/       Generic repository
Helpers/            Ortak yardımcı metotlar
```
