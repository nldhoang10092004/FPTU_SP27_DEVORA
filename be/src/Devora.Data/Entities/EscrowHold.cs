using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class EscrowHold
{
    public Guid Id { get; set; }

    public string SourceType { get; set; } = null!;

    public Guid? OrderId { get; set; }

    public Guid? MilestoneId { get; set; }

    public Guid BuyerId { get; set; }

    public Guid SellerId { get; set; }

    public long Amount { get; set; }

    public long FeeAmount { get; set; }

    public string Currency { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int HoldHours { get; set; }

    public DateTime HeldAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User Buyer { get; set; } = null!;

    public virtual Dispute? Dispute { get; set; }

    public virtual ICollection<EscrowTransition> EscrowTransitions { get; set; } = new List<EscrowTransition>();

    public virtual ICollection<LedgerTransaction> LedgerTransactions { get; set; } = new List<LedgerTransaction>();

    public virtual Milestone? Milestone { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Refund? Refund { get; set; }

    public virtual SellerProfile Seller { get; set; } = null!;
}
