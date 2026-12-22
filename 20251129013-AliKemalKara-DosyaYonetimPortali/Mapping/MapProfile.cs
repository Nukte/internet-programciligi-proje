using AutoMapper;
using FilePortal.Models;
using FilePortal.ViewModels;

namespace FilePortal.Mapping
{
    // Entity <-> ViewModel dönüşüm kuralları. Aynı isimli alanlar otomatik kopyalanır.
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Folder, FolderModel>().ReverseMap();
            CreateMap<FileItem, FileModel>().ReverseMap();
            CreateMap<ActivityLog, ActivityLogModel>().ReverseMap();
            CreateMap<AppRole, RoleModel>().ReverseMap();

            // Paylaşımda dosya adı ve sahibi farklı isimde olduğu için elle gösteriliyor
            CreateMap<Share, ShareModel>()
                .ForMember(m => m.FileName, opt => opt.MapFrom(s => s.FileItem.OriginalName))
                .ForMember(m => m.OwnerName, opt => opt.MapFrom(s => s.FileItem.User.FullName));

            // Kullanıcı: formdan gelen veri parola hash'ini ve Id'yi ezmesin
            CreateMap<AppUser, UserModel>()
                .ForMember(m => m.Password, opt => opt.Ignore());
            CreateMap<UserModel, AppUser>()
                .ForMember(u => u.Id, opt => opt.Ignore())
                .ForMember(u => u.PasswordHash, opt => opt.Ignore())
                .ForMember(u => u.PhotoUrl, opt => opt.Ignore())
                .ForMember(u => u.Created, opt => opt.Ignore());
        }
    }
}
