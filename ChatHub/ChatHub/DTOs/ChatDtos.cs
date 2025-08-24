public record ChatMessageDto
{
    public string Sender { get; set; } = "user";  // now writable anytime
    public string SenderName { get; set; }
    public string Text { get; set; }
}


public record ChatMessageResponseDto
{
    public long Id { get; init; }
    public Guid SessionId { get; init; }
    public string Sender { get; init; }
    public string SenderName { get; init; }
    public string Text { get; init; }
    public DateTime SentAt { get; init; }
    public bool IsRead { get; init; }
}
public class ChatSessionOverviewDto
{
    public int SessionId { get; set; }
    public string UserName { get; set; }
    public int UnreadCount { get; set; }
    public DateTime LastMessageTime { get; set; }
}

