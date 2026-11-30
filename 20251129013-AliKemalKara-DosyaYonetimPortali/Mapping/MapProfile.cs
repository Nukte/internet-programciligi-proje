using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.Entities;
using _20251129013_AliKemalKara_DosyaYonetimPortali.Models.ViewModels;
using AutoMapper;

namespace _20251129013_AliKemalKara_DosyaYonetimPortali.Mapping
{
    // AutoMapper dönüşüm kuralları.
    // Entity (veritabanı sınıfı) ile ViewModel (form/sayfa sınıfı) arasında aynı isimli alanları otomatik kopyalar.
    // Program.cs'teki AddAutoMapper bu sınıfı otomatik bulur.
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            // Kullanici -> KullaniciFormVM
            // Admin "Düzenle" sayfasını açarken veritabanındaki kullanıcıyı forma doldurmak için.
            CreateMap<Kullanici, KullaniciFormVM>()
                .ForMember(vm => vm.Sifre, opt => opt.Ignore()); // Şifre alanı formda hep boş gelsin

            // KullaniciFormVM -> Kullanici
            // Admin formu kaydederken formdaki değerleri kullanıcıya aktarmak için.
            // Formdan gelmemesi gereken alanlar Ignore ile korunur (ör. şifre hash'i ezilmesin).
            CreateMap<KullaniciFormVM, Kullanici>()
                .ForMember(k => k.Id, opt => opt.Ignore())
                .ForMember(k => k.SifreHash, opt => opt.Ignore())
                .ForMember(k => k.KayitTarihi, opt => opt.Ignore())
                .ForMember(k => k.Klasorler, opt => opt.Ignore())
                .ForMember(k => k.Dosyalar, opt => opt.Ignore());

            // KayitVM -> Kullanici
            // Kayıt formundan yeni kullanıcı oluştururken. Sadece AdSoyad ve Email aktarılır;
            // rol, kota, aktiflik gibi alanlar Kullanici sınıfındaki varsayılan değerlerde kalır.
            CreateMap<KayitVM, Kullanici>()
                .ForMember(k => k.Id, opt => opt.Ignore())
                .ForMember(k => k.SifreHash, opt => opt.Ignore())
                .ForMember(k => k.Rol, opt => opt.Ignore())
                .ForMember(k => k.KotaMB, opt => opt.Ignore())
                .ForMember(k => k.AktifMi, opt => opt.Ignore())
                .ForMember(k => k.KayitTarihi, opt => opt.Ignore())
                .ForMember(k => k.Klasorler, opt => opt.Ignore())
                .ForMember(k => k.Dosyalar, opt => opt.Ignore());
        }
    }
}
