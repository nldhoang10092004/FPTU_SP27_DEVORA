using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ProductPageView
{
    public Guid ProductId { get; set; }

    public DateOnly ViewDate { get; set; }

    public string VisitorHash { get; set; } = null!;

    public DateTime FirstSeenAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}
