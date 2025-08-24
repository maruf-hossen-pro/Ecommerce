using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace ChatHub.Models;

public partial class Message
{
    public long Id { get; set; }

    public Guid SessionId { get; set; }

    public string Sender { get; set; } = null!;

    public string? SenderName { get; set; }

    public string Text { get; set; } = null!;

    public DateTime? SentAt { get; set; }

    public bool? IsRead { get; set; }
    [JsonIgnore]
    public virtual ChatSession Session { get; set; } = null!;
}
