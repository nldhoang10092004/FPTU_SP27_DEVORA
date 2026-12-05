using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class EscrowTransition
{
    public Guid Id { get; set; }

    public Guid HoldId { get; set; }

    public string? FromStatus { get; set; }

    public string ToStatus { get; set; } = null!;

    public string ActorType { get; set; } = null!;

    public Guid? ActorId { get; set; }

    public string? Reason { get; set; }

    public string IdempotencyKey { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User? Actor { get; set; }

    public virtual EscrowHold Hold { get; set; } = null!;
}
