using System;
using System.Collections.Generic;


namespace ChatHub.Models;

public partial class ChatSession
{
    public Guid Id { get; set; }

    public string UserId { get; set; } = null!;

    public string? DisplayName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? LastActivityAt { get; set; }


    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
