using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class LedgerTransaction
{
    public Guid Id { get; set; }

    public string TxType { get; set; } = null!;

    public Guid? EscrowHoldId { get; set; }

    public Guid? RefundId { get; set; }

    public string IdempotencyKey { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual EscrowHold? EscrowHold { get; set; }

    public virtual ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();

    public virtual Refund? Refund { get; set; }
}
