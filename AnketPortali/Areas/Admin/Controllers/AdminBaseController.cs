using AnketPortali.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnketPortali.Areas.Admin.Controllers;

/// <summary>
/// Yönetim paneli controller'larının ortak tabanı.
/// Sadece "Admin" rolündeki kullanıcılar erişebilir.
/// </summary>
[Area("Admin")]
[Authorize(Roles = UserRoles.Admin)]
public abstract class AdminBaseController : Controller
{
    protected JsonResult JsonSuccess(string message, object? data = null) =>
        Json(new { success = true, message, data });

    protected JsonResult JsonError(string message) =>
        Json(new { success = false, message });

    protected string FirstModelError() =>
        ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()
        ?? "Geçersiz veri gönderildi.";
}
