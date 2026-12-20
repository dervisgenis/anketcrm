using Internet_1.Helpers;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Areas.Admin.Controllers;

/// <summary>
/// Kullanıcı yönetimi (sadece Admin). Durum, rol ve silme işlemleri AJAX ile yapılır.
/// Rol işlemleri Identity'nin UserManager / RoleManager sınıflarıyla yapılır.
/// </summary>
[Authorize(Roles = UserRoles.Admin)]
public class UserController : AdminBaseController
{
    private readonly IUserRepository _userRepository;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;

    public UserController(IUserRepository userRepository,
                          UserManager<User> userManager,
                          RoleManager<IdentityRole<int>> roleManager)
    {
        _userRepository = userRepository;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // GET: /Admin/User
    public async Task<IActionResult> Index(string? search, string? role)
    {
        ViewBag.AllRoles = await _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name!).ToListAsync();

        return View(new UserIndexViewModel
        {
            Search = search,
            Role = role,
            CurrentUserId = User.GetUserId(),
            Users = await _userRepository.GetListAsync(search, role)
        });
    }

    // [AJAX] POST: /Admin/User/ToggleActive
    // Çağıran: Views/User/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        if (id == User.GetUserId())
            return JsonError("Kendi hesabınızı pasif yapamazsınız.");

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return JsonError("Kullanıcı bulunamadı.");

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        // Security stamp değişince açık oturumu en geç 1 dakikada sonlanır
        if (!user.IsActive)
            await _userManager.UpdateSecurityStampAsync(user);

        return JsonSuccess(user.IsActive ? $"{user.FullName} aktif edildi." : $"{user.FullName} pasif yapıldı.",
                           new { isActive = user.IsActive });
    }

    // [AJAX] GET: /Admin/User/GetRoles/5
    // Çağıran: Views/User/Index.cshtml → $.ajax  |  Cevap: JSON (rol penceresindeki onay kutuları)
    [HttpGet]
    public async Task<IActionResult> GetRoles(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return JsonError("Kullanıcı bulunamadı.");

        var userRoles = await _userManager.GetRolesAsync(user);
        var allRoles = await _roleManager.Roles.OrderBy(r => r.Name).Select(r => r.Name!).ToListAsync();

        var options = allRoles.Select(r => new UserRoleOptionViewModel
        {
            Name = r,
            DisplayName = UserRoles.DisplayName(r),
            Selected = userRoles.Contains(r)
        });

        return JsonSuccess("", new { fullName = user.FullName, roles = options });
    }

    // [AJAX] POST: /Admin/User/UpdateRoles
    // Çağıran: Views/User/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRoles(int id, List<string>? roles)
    {
        roles ??= new List<string>();

        if (id == User.GetUserId() && !roles.Contains(UserRoles.Admin))
            return JsonError("Kendi hesabınızdan Yönetici rolünü kaldıramazsınız.");

        if (roles.Count == 0)
            return JsonError("Kullanıcının en az bir rolü olmalıdır.");

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user == null) return JsonError("Kullanıcı bulunamadı.");

        // Sadece var olan rolleri kabul et
        foreach (var role in roles)
            if (!await _roleManager.RoleExistsAsync(role))
                return JsonError($"\"{role}\" adında bir rol yok.");

        var current = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, current.Except(roles));
        await _userManager.AddToRolesAsync(user, roles.Except(current));

        return JsonSuccess($"{user.FullName} kullanıcısının rolleri güncellendi.",
                           new { roles = roles.Select(UserRoles.DisplayName) });
    }

    // [AJAX] POST: /Admin/User/Delete
    // Çağıran: Views/User/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (id == User.GetUserId())
            return JsonError("Kendi hesabınızı silemezsiniz.");

        if (!await _userRepository.AnyAsync(u => u.Id == id))
            return JsonError("Kullanıcı bulunamadı.");

        await _userRepository.DeleteWithDetailsAsync(id);
        return JsonSuccess("Kullanıcı ve oluşturduğu anketler silindi.");
    }
}
