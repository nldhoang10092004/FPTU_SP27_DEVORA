using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Bid
{
    public Guid Id { get; set; }

    public Guid RequestId { get; set; }

    public Guid SellerId { get; set; }

    public long Amount { get; set; }

    public int TimelineDays { get; set; }

    public string Approach { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<BidRevision> BidRevisions { get; set; } = new List<BidRevision>();

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual CustomRequest Request { get; set; } = null!;

    public virtual SellerProfile Seller { get; set; } = null!;
}
