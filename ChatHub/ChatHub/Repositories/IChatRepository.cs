using ChatHub.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChatHub.Repositories
{
    public interface IChatRepository
    {
        Task<ChatSession> CreateSessionAsync(ChatSession session);
        Task<ChatSession> GetSessionAsync(Guid sessionId);
        Task<IEnumerable<ChatSession>> GetAllSessionsAsync();
        Task AddMessageAsync(Message message);
        Task<IEnumerable<Message>> GetMessagesAsync(Guid sessionId);
    }
}