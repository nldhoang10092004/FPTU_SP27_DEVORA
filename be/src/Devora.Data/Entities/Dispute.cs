using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Dispute
{
    public Guid Id { get; set; }

    public Guid EscrowHoldId { get; set; }

    public Guid OpenedBy { get; set; }

    public string ReasonCode { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;

    public Guid? DecidedBy { get; set; }

    public DateTime? DecidedAt { get; set; }

    public string? DecisionReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? DecidedByNavigation { get; set; }

    public virtual ICollection<DisputeEvidence> DisputeEvidences { get; set; } = new List<DisputeEvidence>();

    public virtual ICollection<DisputeMessage> DisputeMessages { get; set; } = new List<DisputeMessage>();

    public virtual EscrowHold EscrowHold { get; set; } = null!;

    public virtual User OpenedByNavigation { get; set; } = null!;

    public virtual ICollection<Refund> Refunds { get; set; } = new List<Refund>();
}
