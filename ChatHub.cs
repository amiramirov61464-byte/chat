using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string chatName, string sender, string text)
        {
            await Clients.All.SendAsync("ReceiveMessage", chatName, sender, text);
        }
    }
}