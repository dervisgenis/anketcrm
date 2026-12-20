using Internet_1.Controllers;
using Internet_1.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Internet_1.Areas.Admin.Controllers;

/// <summary>
/// Yönetim paneli controller'larının ortak tabanı.
/// Admin ve Moderator rollerindeki kullanıcılar erişebilir.
/// Kullanıcı ve rol sayfaları ayrıca sadece Admin rolüne açıktır.
/// </summary>
[Area("Admin")]
[Authorize(Roles = UserRoles.PanelRoles)]
public abstract class AdminBaseController : BaseController
{
}
