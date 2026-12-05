using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Order
{
    public Guid Id { get; set; }

    public Guid BuyerId { get; set; }

    public Guid SellerId { get; set; }

    public Guid ProductId { get; set; }

    public Guid ProductVersionId { get; set; }

    public Guid PaymentAttemptId { get; set; }

    public string TitleSnapshot { get; set; } = null!;

    public long PriceSnapshot { get; set; }

    public int FeeBps { get; set; }

    public long FeeAmount { get; set; }

    public long SellerNet { get; set; }

    public string Currency { get; set; } = null!;

    public string LicenseType { get; set; } = null!;

    public string LicenseTermsSnapshot { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User Buyer { get; set; } = null!;

    public virtual Conversation? Conversation { get; set; }

    public virtual ICollection<DownloadEvent> DownloadEvents { get; set; } = new List<DownloadEvent>();

    public virtual EscrowHold? EscrowHold { get; set; }

    public virtual OrderLicense? OrderLicense { get; set; }

    public virtual PaymentAttempt PaymentAttempt { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual ProductVersion ProductVersion { get; set; } = null!;

    public virtual Review? Review { get; set; }

    public virtual SellerProfile Seller { get; set; } = null!;

    public virtual ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
}
