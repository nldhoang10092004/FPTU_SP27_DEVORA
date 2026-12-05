using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class SellerNotificationPreference
{
    public Guid UserId { get; set; }

    public bool EmailNewOrder { get; set; }

    public bool EmailDispute { get; set; }

    public bool EmailReview { get; set; }

    public bool EmailQuestion { get; set; }

    public bool EmailWeeklySummary { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual SellerProfile User { get; set; } = null!;
}
