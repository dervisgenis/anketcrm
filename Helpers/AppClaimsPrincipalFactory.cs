using System.Security.Claims;
using Internet_1.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Internet_1.Helpers;

/// <summary>
/// Identity, giriş yapan kullanıcı için cookie'ye Id, e-posta ve rol claim'lerini yazar.
/// Bu sınıf bunlara "FullName" claim'ini ekler; böylece menüde ad soyad gösterilebilir.
/// </summary>
public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<User, IdentityRole<int>>
{
    public const string FullNameClaim = "FullName";

    public AppClaimsPrincipalFactory(UserManager<User> userManager,
                                     RoleManager<IdentityRole<int>> roleManager,
                                     IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options) { }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(User user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(FullNameClaim, user.FullName));
        return identity;
    }
}
