using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Refund
{
    public Guid Id { get; set; }

    public Guid EscrowHoldId { get; set; }

    public Guid? DisputeId { get; set; }

    public long Amount { get; set; }

    public string Currency { get; set; } = null!;

    public string Reason { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? ExternalReference { get; set; }

    public Guid? RequestedBy { get; set; }

    public Guid? ConfirmedBy { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? ConfirmedByNavigation { get; set; }

    public virtual Dispute? Dispute { get; set; }

    public virtual EscrowHold EscrowHold { get; set; } = null!;

    public virtual ICollection<LedgerTransaction> LedgerTransactions { get; set; } = new List<LedgerTransaction>();

    public virtual User? RequestedByNavigation { get; set; }
}
