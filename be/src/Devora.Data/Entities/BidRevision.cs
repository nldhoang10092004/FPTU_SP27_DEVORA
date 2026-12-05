using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class BidRevision
{
    public Guid Id { get; set; }

    public Guid BidId { get; set; }

    public long Amount { get; set; }

    public int TimelineDays { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Bid Bid { get; set; } = null!;
}
