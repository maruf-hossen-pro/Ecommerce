using ChatHub.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChatHub.Services
{
    public interface IChatService
    {
        Task<ChatSession> StartSessionAsync(string userId, string displayName);
        Task SendMessageAsync(Guid sessionId, string sender, string senderName, string text);
        Task<ChatSession> GetSessionAsync(Guid sessionId);
        Task<IEnumerable<ChatSession>> GetSessionsAsync();
        Task<IEnumerable<Message>> GetMessagesAsync(Guid sessionId);
    }
}