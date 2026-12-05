using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class AuditEvent
{
    public Guid Id { get; set; }

    public Guid? ActorId { get; set; }

    public string? ActorRole { get; set; }

    public string Action { get; set; } = null!;

    public string EntityType { get; set; } = null!;

    public string? EntityId { get; set; }

    public byte[]? IpEnc { get; set; }

    public string? Data { get; set; }

    public DateTime? RetentionUntil { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? Actor { get; set; }
}
