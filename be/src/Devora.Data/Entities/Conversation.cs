using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Conversation
{
    public Guid Id { get; set; }

    public string ContextType { get; set; } = null!;

    public Guid? ProductId { get; set; }

    public Guid? OrderId { get; set; }

    public Guid? ContractId { get; set; }

    public Guid? RequestId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Contract? Contract { get; set; }

    public virtual ICollection<ConversationParticipant> ConversationParticipants { get; set; } = new List<ConversationParticipant>();

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();

    public virtual Order? Order { get; set; }

    public virtual Product? Product { get; set; }

    public virtual CustomRequest? Request { get; set; }
}
