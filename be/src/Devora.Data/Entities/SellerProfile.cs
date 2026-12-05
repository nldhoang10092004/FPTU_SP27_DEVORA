using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class SellerProfile
{
    public Guid UserId { get; set; }

    public string ShopName { get; set; } = null!;

    public string? PortfolioUrl { get; set; }

    public string? Bio { get; set; }

    public List<string> Specialties { get; set; } = null!;

    public string VerificationStatus { get; set; } = null!;

    public DateTime? VerifiedAt { get; set; }

    public DateTime? SuspendedAt { get; set; }

    public string? SuspensionReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual ICollection<EscrowHold> EscrowHolds { get; set; } = new List<EscrowHold>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual SellerBalance? SellerBalance { get; set; }

    public virtual SellerNotificationPreference? SellerNotificationPreference { get; set; }

    public virtual SellerVerification? SellerVerification { get; set; }

    public virtual User User { get; set; } = null!;
}
