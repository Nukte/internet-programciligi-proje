# Dosya Yönetim Portalı

İnternet Programcılığı I dersi proje ödevi. Ali Kemal Kara, 20251129013.

ASP.NET Core 8 MVC ile geliştirilmiş, Google Drive benzeri bir dosya yönetim portalı. Kullanıcılar dosyalarını klasörlerde saklar ve linkle paylaşır; yöneticiler bütün sistemi tek bir panelden yönetir.

![Dosyalarım ve paylaşım linki](docs/ekran/paylasim.jpg)

## Teknolojiler

ASP.NET Core 8 MVC · EF Core 8 Code-First (SQL Server LocalDB) · ASP.NET Core Identity · Repository deseni · AutoMapper · SignalR · jQuery AJAX · Bootstrap 5 · Notyf

## Özellikler

**Kullanıcı**
- Kullanıcı adıyla giriş, fotoğraflı kayıt, Türkçe hata mesajları, 3 hatalı girişte kilitleme
- İç içe klasörler, dosya yükleme (uzantı, 20 MB ve kota kontrolü), indirme
- 7 gün geçerli paylaşım linki (giriş yapmadan indirilebilir)
- Çöp kutusu: geri alma ve kalıcı silme

**Yönetim paneli** (`/Admin`, sadece Admin rolü)
- Dashboard: istatistikler ve son işlemler, **SignalR** ile sayfa yenilenmeden güncellenir
- Kullanıcı yönetimi: ekleme, düzenleme, kota, **AJAX** ile aktif/pasif yapma
- Rol yönetimi ve kullanıcılara rol atama
- Bütün dosyalar (filtreleme), paylaşım linkleri, işlem geçmişi

## Ekran Görüntüleri

| Kayıt | Dashboard |
|---|---|
| ![Kayıt](docs/ekran/kayit.jpg) | ![Dashboard](docs/ekran/dashboard.jpg) |
| **Kullanıcılar** | **Dosyalar** |
| ![Kullanıcılar](docs/ekran/kullanicilar.jpg) | ![Dosyalar](docs/ekran/dosyalar.jpg) |

**SignalR canlı güncelleme:** Solda yönetici paneli, sağda kullanıcı. Kullanıcı dosya yükleyip paylaşınca yönetici sayfası kendiliğinden güncelleniyor.

![SignalR](docs/ekran/signalr.jpg)

## Kurulum

1. `.sln` dosyasını Visual Studio ile açın.
2. Gerekirse `appsettings.json` içindeki `sqlCon` bağlantısını değiştirin (varsayılan `(localdb)\MSSQLLocalDB`, veritabanı `FilePortalDb`).
3. Çalıştırın. Migration'lar, roller ve varsayılan kullanıcılar açılışta otomatik eklenir.

| Rol | Kullanıcı Adı | Parola |
|---|---|---|
| Admin | admin | Admin123! |
| Uye | demo | Demo123! |

## Proje Yapısı

```
Controllers/   Home, MyFiles (kullanıcı) · Admin, User, Role, File, Share, Log (yönetim)
Models/        Entity'ler (BaseEntity'den türer), AppDbContext, SeedData
Repositories/  GenericRepository ve tablo repository'leri
ViewModels/    Form ve sayfa modelleri
Hubs/          GeneralHub (SignalR, /general-hub)
Mapping/       AutoMapper profili
```
