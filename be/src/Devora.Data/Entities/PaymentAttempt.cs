using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class PaymentAttempt
{
    public Guid Id { get; set; }

    public string Purpose { get; set; } = null!;

    public Guid BuyerId { get; set; }

    public Guid? ProductId { get; set; }

    public Guid? MilestoneId { get; set; }

    public string ReferenceCode { get; set; } = null!;

    public string Provider { get; set; } = null!;

    public long ExpectedAmount { get; set; }

    public string Currency { get; set; } = null!;

    public int FeeBps { get; set; }

    public string Status { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public DateTime? PaidAt { get; set; }

    public long? PaidAmount { get; set; }

    public string? ProviderTxnId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User Buyer { get; set; } = null!;

    public virtual Milestone? Milestone { get; set; }

    public virtual Order? Order { get; set; }

    public virtual ICollection<PaymentWebhookEvent> PaymentWebhookEvents { get; set; } = new List<PaymentWebhookEvent>();

    public virtual Product? Product { get; set; }
}
