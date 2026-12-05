using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class SupportTicketAttachment
{
    public Guid Id { get; set; }

    public Guid MessageId { get; set; }

    public string StorageKey { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long SizeBytes { get; set; }

    public string OriginalName { get; set; } = null!;

    public int Position { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual SupportTicketMessage Message { get; set; } = null!;
}
