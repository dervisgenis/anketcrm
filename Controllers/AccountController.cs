using Internet_1.Helpers;
using Internet_1.Hubs;
using Internet_1.Models.Entities;
using Internet_1.Repositories.Abstract;
using Internet_1.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Internet_1.Controllers;

/// <summary>
/// ASP.NET Identity ile giriş, kayıt, çıkış, profil ve şifre işlemleri.
/// Identity, oturum bilgisini cookie'de tutar (ayarlar Program.cs → ConfigureApplicationCookie).
/// </summary>
public class AccountController : Controller
{
    private readonly UserManager<User> _userManager;       // kullanıcı oluşturma, şifre, rol
    private readonly SignInManager<User> _signInManager;   // giriş / çıkış (cookie)
    private readonly ISurveyRepository _surveyRepository;
    private readonly ISurveyResponseRepository _responseRepository;
    private readonly IHubContext<AdminHub> _adminHub;

    public AccountController(UserManager<User> userManager,
                             SignInManager<User> signInManager,
                             ISurveyRepository surveyRepository,
                             ISurveyResponseRepository responseRepository,
                             IHubContext<AdminHub> adminHub)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _surveyRepository = surveyRepository;
        _responseRepository = responseRepository;
        _adminHub = adminHub;
    }

    // ===================== GİRİŞ =====================

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToHome();

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Hesabınız pasif durumdadır. Lütfen yönetici ile iletişime geçin.");
            return View(model);
        }

        // Identity şifreyi kontrol eder ve başarılıysa cookie'yi oluşturur
        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Hesabınız 5 dakika kilitlendi.");
            return View(model);
        }

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        user.LastLoginAt = DateTime.Now;
        await _userManager.UpdateAsync(user);

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        var roles = await _userManager.GetRolesAsync(user);
        return roles.Contains(UserRoles.Admin) || roles.Contains(UserRoles.Moderator)
            ? RedirectToAction("Index", "Home", new { area = "Admin" })
            : RedirectToAction("Index", "Home");
    }

    // ===================== KAYIT =====================

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToHome();

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim();
        var user = new User
        {
            FullName = model.FullName.Trim(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            IsActive = true,
            LastLoginAt = DateTime.Now
        };

        // Identity kullanıcıyı oluşturur; şifreyi hash'ler, e-posta tekrarını kontrol eder
        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        // Yeni her kullanıcı "User" (Üye) rolüyle başlar
        await _userManager.AddToRoleAsync(user, UserRoles.User);
        await _signInManager.SignInAsync(user, isPersistent: false);

        // SignalR: yönetim paneline "yeni üye" bildirimi
        await _adminHub.Clients.All.SendAsync("NewUser", new
        {
            fullName = user.FullName,
            email = user.Email,
            time = DateTime.Now.ToString("HH:mm")
        });

        TempData["Success"] = $"Hoş geldiniz {user.FullName}! Hesabınız oluşturuldu.";
        return RedirectToAction("Index", "Home");
    }

    // ===================== ÇIKIŞ =====================

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();   // cookie silinir
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    // ===================== PROFİL =====================

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        return View(await BuildProfileAsync(user));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (!ModelState.IsValid)
        {
            var vm = await BuildProfileAsync(user);
            vm.FullName = model.FullName;
            return View(vm);
        }

        user.FullName = model.FullName.Trim();
        await _userManager.UpdateAsync(user);
        await _signInManager.RefreshSignInAsync(user);   // menüdeki ad soyad güncellensin

        TempData["Success"] = "Profil bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Profile));
    }

    // ===================== ŞİFRE DEĞİŞTİR =====================

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "Şifreniz değiştirildi.";
        return RedirectToAction(nameof(Profile));
    }

    // ---------------------------------------------------------------

    private async Task<ProfileViewModel> BuildProfileAsync(User user) => new()
    {
        FullName = user.FullName,
        Email = user.Email ?? "",
        Roles = (await _userManager.GetRolesAsync(user)).ToList(),
        CreatedAt = user.CreatedAt,
        SurveyCount = await _surveyRepository.CountAsync(s => s.UserId == user.Id),
        ResponseCount = await _responseRepository.CountAsync(r => r.UserId == user.Id)
    };

    private IActionResult RedirectToHome() =>
        User.CanUsePanel()
            ? RedirectToAction("Index", "Home", new { area = "Admin" })
            : RedirectToAction("Index", "Home");
}
