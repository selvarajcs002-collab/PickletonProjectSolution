using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace PickleonProjectSolution.Hubs
{
    public class NotificationHub : Hub
    {
        // Users can join a group with their UserId to receive targeted notifications
        public async Task JoinGroup(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }

        public async Task LeaveGroup(string userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
        }
    }
}
