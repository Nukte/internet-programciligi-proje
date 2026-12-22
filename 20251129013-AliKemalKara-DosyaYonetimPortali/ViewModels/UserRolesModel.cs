namespace FilePortal.ViewModels
{
    // Admin panelinde bir kullanıcıya rol atama sayfası
    public class UserRolesModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public List<RoleCheckModel> Roles { get; set; } = new List<RoleCheckModel>();
    }

    // Rol listesindeki her satır: rol adı ve kullanıcının bu rolde olup olmadığı
    public class RoleCheckModel
    {
        public string RoleName { get; set; }
        public bool IsSelected { get; set; }
    }
}
