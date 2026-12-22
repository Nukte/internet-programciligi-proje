using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using FilePortal.Models;

namespace FilePortal.Helpers
{
    // Giriş yapınca oluşturulan cookie'ye Identity'nin standart claim'lerine (Id, UserName, Role)
    // ek olarak FullName ve PhotoUrl claim'lerini ekler. Layout'ta kullanıcının adı ve fotoğrafı buradan okunur.
    public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsPrincipalFactory(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options)
        {
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName));
            identity.AddClaim(new Claim("PhotoUrl", user.PhotoUrl));
            return identity;
        }
    }
}
