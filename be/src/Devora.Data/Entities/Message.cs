using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Message
{
    public Guid Id { get; set; }

    public Guid ConversationId { get; set; }

    public Guid SenderId { get; set; }

    public string Body { get; set; } = null!;

    public bool IsHidden { get; set; }

    public DateTime? EditedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Conversation Conversation { get; set; } = null!;

    public virtual ICollection<MessageAttachment> MessageAttachments { get; set; } = new List<MessageAttachment>();

    public virtual User Sender { get; set; } = null!;
}
