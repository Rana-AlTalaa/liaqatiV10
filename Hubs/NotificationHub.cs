using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace liaqatiV10.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
    }
}
