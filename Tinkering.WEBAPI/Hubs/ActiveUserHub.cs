using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Tinkering.Application.Interfaces;

namespace Tinkering.WEBAPI.Hubs
{
    /// <summary>
    /// SignalR Hub để track active users theo thời gian thực
    /// </summary>
    public class ActiveUserHub : Hub
    {
        private readonly IActiveUserService _activeUserService;

        public ActiveUserHub(IActiveUserService activeUserService)
        {
            _activeUserService = activeUserService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                _activeUserService.AddActiveUser(userId, Context.ConnectionId);
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                _activeUserService.RemoveActiveUser(userId, Context.ConnectionId);
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}

