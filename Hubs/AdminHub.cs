using Internet_1.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Internet_1.Hubs;

/// <summary>
/// Yönetim panelinin SignalR hub'ı. Adresi: /hubs/admin (Program.cs → MapHub)
///
/// Sunucudan panele gönderilen mesajlar:
///   NewResponse  → bir anket yanıtlandı        (Controllers/SurveyController.Fill)
///   NewUser      → yeni üye kaydoldu           (Controllers/AccountController.Register)
///   NewSurvey    → üye yeni anket oluşturdu     (Controllers/MySurveyController.Create)
///   OnlineCount  → panelde açık olan yönetici sayısı (aşağıda)
///
/// Bu mesajları dinleyen JavaScript: Areas/Admin/Views/Shared/_AdminLayout.cshtml
/// </summary>
[Authorize(Roles = UserRoles.PanelRoles)]
public class AdminHub : Hub
{
    private static int _onlineCount;

    // Bir yönetici paneli açtığında
    public override async Task OnConnectedAsync()
    {
        var count = Interlocked.Increment(ref _onlineCount);
        await Clients.All.SendAsync("OnlineCount", count);
        await base.OnConnectedAsync();
    }

    // Bir yönetici paneli kapattığında
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var count = Interlocked.Decrement(ref _onlineCount);
        await Clients.All.SendAsync("OnlineCount", count);
        await base.OnDisconnectedAsync(exception);
    }
}
