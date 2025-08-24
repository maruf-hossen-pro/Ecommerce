using ChatHub.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatHub.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly ChatHubContext _context;
        public ChatRepository(ChatHubContext context) => _context = context;

        public async Task<ChatSession> CreateSessionAsync(ChatSession session)
        {
            _context.ChatSessions.Add(session);
            await _context.SaveChangesAsync();
            return session;
        }

        public async Task AddMessageAsync(Message message)
        {
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
        }

        public Task<IEnumerable<Message>> GetMessagesAsync(Guid sessionId)
        {
            return Task.FromResult<IEnumerable<Message>>(
                _context.Messages
                .Where(m => m.SessionId == sessionId)
                .OrderBy(m => m.SentAt)
                .AsEnumerable()
            );
        }

        public async Task<IEnumerable<ChatSession>> GetAllSessionsAsync()
        {
            return await _context.ChatSessions
                .OrderByDescending(s => s.LastActivityAt)
                .ToListAsync();
        }
        public async Task<ChatSession> GetSessionAsync(Guid sessionId)
        {
            return await _context.ChatSessions
                .FirstOrDefaultAsync(s => s.Id == sessionId);
        }

    }
}
