using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Controllers;

/// <summary>AJAX metotlarının ortak JSON cevapları.</summary>
public abstract class BaseController : Controller
{
    protected JsonResult JsonSuccess(string message, object? data = null) =>
        Json(new { success = true, message, data });

    protected JsonResult JsonError(string message) =>
        Json(new { success = false, message });

    protected string FirstModelError() =>
        ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault()
        ?? "Geçersiz veri gönderildi.";
}
