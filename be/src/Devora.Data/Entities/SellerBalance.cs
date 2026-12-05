using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class SellerBalance
{
    public Guid SellerId { get; set; }

    public long Available { get; set; }

    public string Currency { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }

    public virtual SellerProfile Seller { get; set; } = null!;
}
