using ChatHub.DTOs;
using ChatHub.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ChatHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartSession([FromQuery] string userId, [FromQuery] string displayName)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(displayName))
            {
                return BadRequest("userId and displayName are required.");
            }

            var session = await _chatService.StartSessionAsync(userId, displayName);
            return Ok(session);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage(Guid sessionId, [FromBody] ChatMessageDto message)
        {
            if (message == null || string.IsNullOrEmpty(message.Text))
            {
                return BadRequest("Invalid message data.");
            }

            // Default to "user" and "Guest" for sender and senderName
            string sender = message.Sender ?? "user";
            string senderName = message.SenderName ?? "Guest";

            await _chatService.SendMessageAsync(sessionId, sender, senderName, message.Text);
            return Ok();
        }

        [HttpGet("sessions")]
        public async Task<IActionResult> GetSessions()
        {
            var sessions = await _chatService.GetSessionsAsync();
            return Ok(sessions);
        }

        [HttpGet("messages/{sessionId}")]
        public async Task<IActionResult> GetMessages(Guid sessionId)
        {
            var session = await _chatService.GetSessionAsync(sessionId);
            if (session == null)
            {
                return NotFound("Session not found.");
            }

            var messages = await _chatService.GetMessagesAsync(sessionId);
            return Ok(messages);
        }
    }
}