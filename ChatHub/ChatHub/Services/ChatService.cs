using ChatHub.Models;
using ChatHub.Repositories;
using Microsoft.AspNetCore.SignalR;
using ChatHub.Hubs;

namespace ChatHub.Services
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _repo;
        private readonly IHubContext<ChatHub.Hubs.ChatHub> _hubContext;

        public ChatService(IChatRepository repo, IHubContext<ChatHub.Hubs.ChatHub> hubContext)
        {
            _repo = repo;
            _hubContext = hubContext;
        }

        public async Task<ChatSession> StartSessionAsync(string userId, string displayName)
        {
            var session = await _repo.CreateSessionAsync(new ChatSession
            {
                UserId = userId,
                DisplayName = displayName,
                CreatedAt = DateTime.UtcNow,
                LastActivityAt = DateTime.UtcNow
            });

            // Notify admins of the new session
            await _hubContext.Clients.Group("Admins").SendAsync("NewSession", session);

            return session;
        }

        public async Task SendMessageAsync(Guid sessionId, string sender, string senderName, string text)
        {
            var msg = new Message
            {
                SessionId = sessionId,
                Sender = sender,
                SenderName = senderName,
                Text = text,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            await _repo.AddMessageAsync(msg);

            // Broadcast to admins and the specific session
            await _hubContext.Clients.Group("Admins").SendAsync("ReceiveMessage", sessionId, msg);
            await _hubContext.Clients.Group(sessionId.ToString()).SendAsync("ReceiveMessage", sessionId, msg);
        }

        public async Task<ChatSession> GetSessionAsync(Guid sessionId)
        {
            return await _repo.GetSessionAsync(sessionId);
        }

        public async Task<IEnumerable<ChatSession>> GetSessionsAsync()
        {
            return await _repo.GetAllSessionsAsync();
        }

        public async Task<IEnumerable<Message>> GetMessagesAsync(Guid sessionId)
        {
            return await _repo.GetMessagesAsync(sessionId);
        }
    }
}