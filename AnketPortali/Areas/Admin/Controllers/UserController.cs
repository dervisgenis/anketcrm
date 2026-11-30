using AnketPortali.Helpers;
using AnketPortali.Models.Entities;
using AnketPortali.Repositories;
using AnketPortali.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortali.Areas.Admin.Controllers;

/// <summary>Kullanıcı yönetimi. Durum, rol ve silme işlemleri AJAX ile yapılır.</summary>
public class UserController : AdminBaseController
{
    private readonly IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    // GET: /Admin/User
    public async Task<IActionResult> Index(string? search, string? role)
    {
        return View(new UserIndexViewModel
        {
            Search = search,
            Role = role,
            CurrentUserId = User.GetUserId(),
            Users = await _userRepository.GetListAsync(search, role)
        });
    }

    // POST: /Admin/User/ToggleActive
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        if (id == User.GetUserId())
            return JsonError("Kendi hesabınızı pasif yapamazsınız.");

        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return JsonError("Kullanıcı bulunamadı.");

        user.IsActive = !user.IsActive;
        _userRepository.Update(user);
        await _userRepository.SaveAsync();

        return JsonSuccess(user.IsActive ? $"{user.FullName} aktif edildi." : $"{user.FullName} pasif yapıldı.",
                           new { isActive = user.IsActive });
    }

    // POST: /Admin/User/ChangeRole
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(int id, string role)
    {
        if (role != UserRoles.Admin && role != UserRoles.User)
            return JsonError("Geçersiz rol.");

        if (id == User.GetUserId())
            return JsonError("Kendi rolünüzü değiştiremezsiniz.");

        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return JsonError("Kullanıcı bulunamadı.");

        user.Role = role;
        _userRepository.Update(user);
        await _userRepository.SaveAsync();

        return JsonSuccess($"{user.FullName} kullanıcısının rolü \"{(role == UserRoles.Admin ? "Yönetici" : "Üye")}\" olarak güncellendi. " +
                           "Değişiklik, kullanıcının bir sonraki girişinde geçerli olur.");
    }

    // POST: /Admin/User/Delete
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
