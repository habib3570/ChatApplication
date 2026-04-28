using ChatApplication.Data;
using ChatApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatApplication.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _db;

        public ChatHub(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task SendMessage(string text)
        {
            var userId = Context.UserIdentifier;
            var userName = Context.User?.Identity?.Name ?? "Unknown";

            if (string.IsNullOrWhiteSpace(text)) return;

            var message = new Message
            {
                Text = text.Trim(),
                When = DateTime.Now,
                UserId = userId
            };

            _db.Messages.Add(message);
            await _db.SaveChangesAsync();

            await Clients.All.SendAsync("ReceiveMessage", new
            {
                userName,
                text = message.Text,
                when = message.When.ToString("hh:mm tt")
            });
        }

        public override async Task OnConnectedAsync()
        {
            var userName = Context.User?.Identity?.Name ?? "Someone";
            await Clients.Others.SendAsync("UserConnected", userName);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userName = Context.User?.Identity?.Name ?? "Someone";
            await Clients.Others.SendAsync("UserDisconnected", userName);
            await base.OnDisconnectedAsync(exception);
        }
    }
}