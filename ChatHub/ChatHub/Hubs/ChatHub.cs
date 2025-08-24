using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;
using ChatHub.Services;
using System.Linq;

namespace ChatHub.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        public override async Task OnConnectedAsync()
        {
            if (Context.User?.Identity?.IsAuthenticated == true)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admins");

                // Send existing sessions to the newly connected admin
                var sessions = await _chatService.GetSessionsAsync();
                await Clients.Caller.SendAsync("ReceiveSessions", sessions);
            }
            await base.OnConnectedAsync();
        }

        public async Task SendMessage(Guid sessionId, string sender, string senderName, string text)
        {
            // Save to DB
            await _chatService.SendMessageAsync(sessionId, sender, senderName, text);

            // Get latest message
            var messages = await _chatService.GetMessagesAsync(sessionId);
            var latestMessage = messages.LastOrDefault();
            if (latestMessage == null) return;

            // Send to all admins
            await Clients.Group("Admins").SendAsync("ReceiveMessage", sessionId, latestMessage);

            // Send to the specific session's user group
            await Clients.Group(sessionId.ToString()).SendAsync("ReceiveMessage", sessionId, latestMessage);
        }

        public async Task StartSession(Guid sessionId, string userId, string displayName)
        {
            var session = await _chatService.GetSessionAsync(sessionId);
            await Clients.Group("Admins").SendAsync("NewSession", session);
        }

        public async Task JoinSessionGroup(Guid sessionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());
        }
    }
}
