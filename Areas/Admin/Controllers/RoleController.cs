using Internet_1.Models.Entities;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Internet_1.Areas.Admin.Controllers;

/// <summary>
/// Rol (yetki) yönetimi (sadece Admin). Roller Identity'nin AspNetRoles tablosunda,
/// kullanıcı-rol eşleşmeleri AspNetUserRoles tablosunda tutulur.
/// Admin, Moderator ve User sistem rolleridir; silinemez.
/// </summary>
[Authorize(Roles = UserRoles.Admin)]
public class RoleController : AdminBaseController
{
    private readonly RoleManager<IdentityRole<int>> _roleManager;
    private readonly UserManager<User> _userManager;

    public RoleController(RoleManager<IdentityRole<int>> roleManager, UserManager<User> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    // GET: /Admin/Role
    public async Task<IActionResult> Index()
    {
        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();

        var list = new List<RoleListItemViewModel>();
        foreach (var role in roles)
        {
            list.Add(new RoleListItemViewModel
            {
                Id = role.Id,
                Name = role.Name!,
                UserCount = (await _userManager.GetUsersInRoleAsync(role.Name!)).Count,
                IsSystemRole = UserRoles.SystemRoles.Contains(role.Name)
            });
        }

        return View(list);
    }

    // [AJAX] POST: /Admin/Role/Create
    // Çağıran: Views/Role/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        name = (name ?? "").Trim();
        if (name.Length < 2 || name.Length > 50)
            return JsonError("Rol adı 2-50 karakter olmalıdır.");

        var result = await _roleManager.CreateAsync(new IdentityRole<int>(name));
        if (!result.Succeeded)
            return JsonError(result.Errors.First().Description);

        return JsonSuccess($"\"{name}\" rolü eklendi.");
    }

    // [AJAX] POST: /Admin/Role/Delete
    // Çağıran: Views/Role/Index.cshtml → $.ajax  |  Cevap: JSON
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null) return JsonError("Rol bulunamadı.");

        if (UserRoles.SystemRoles.Contains(role.Name))
            return JsonError("Sistem rolleri (Admin, Moderator, User) silinemez.");

        var userCount = (await _userManager.GetUsersInRoleAsync(role.Name!)).Count;
        if (userCount > 0)
            return JsonError($"Bu rolde {userCount} kullanıcı var. Önce kullanıcılardan bu rolü kaldırın.");

        await _roleManager.DeleteAsync(role);
        return JsonSuccess($"\"{role.Name}\" rolü silindi.");
    }
}
