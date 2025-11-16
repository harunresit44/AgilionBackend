using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace AgilionBackend.Hubs
{
    public class RoomHub : Hub
    {
        // Bir kullanıcı belirli bir odaya katılmak istediğinde
        public async Task JoinRoom(int roomCode)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomCode.ToString());
            await Clients.Group(roomCode.ToString())
                .SendAsync("ReceiveMessage", $"Bir kullanıcı odaya katıldı: {Context.ConnectionId}");
        }

        // Odadan çıkmak isterse
        public async Task LeaveRoom(int roomCode)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomCode.ToString());
            await Clients.Group(roomCode.ToString())
                .SendAsync("ReceiveMessage", $"Bir kullanıcı odadan ayrıldı: {Context.ConnectionId}");
        }

        // Odadaki herkese mesaj yaymak
        public async Task SendMessageToRoom(int roomCode, string message)
        {
            await Clients.Group(roomCode.ToString()).SendAsync("ReceiveMessage", message);
        }
    }
}
