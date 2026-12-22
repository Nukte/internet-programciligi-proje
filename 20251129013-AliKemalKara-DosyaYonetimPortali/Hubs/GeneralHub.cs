using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FilePortal.Hubs
{
    // SignalR hub'ı. Admin dashboard'u bu hub'a bağlanır (/general-hub).
    // Mesajlar controller'lardan IHubContext<GeneralHub> ile gönderilir, burada metot yazmaya gerek yok.
    // Sadece Admin rolü bağlanabilir; böylece işlem bilgileri normal üyelere gitmez.
    [Authorize(Roles = "Admin")]
    public class GeneralHub : Hub
    {
        public GeneralHub()
        {
        }
    }
}
