using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Contract
{
    public Guid Id { get; set; }

    public Guid RequestId { get; set; }

    public Guid BidId { get; set; }

    public Guid BuyerId { get; set; }

    public Guid SellerId { get; set; }

    public long TotalAmount { get; set; }

    public string Currency { get; set; } = null!;

    public int RevisionLimit { get; set; }

    public string TermsSnapshot { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? CancelledAt { get; set; }

    public string? CancelReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Bid Bid { get; set; } = null!;

    public virtual User Buyer { get; set; } = null!;

    public virtual ICollection<ContractChangeRequest> ContractChangeRequests { get; set; } = new List<ContractChangeRequest>();

    public virtual Conversation? Conversation { get; set; }

    public virtual ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();

    public virtual SellerProfile Seller { get; set; } = null!;
}
