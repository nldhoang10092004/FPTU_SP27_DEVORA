using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class SellerVerification
{
    public Guid Id { get; set; }

    public Guid SellerId { get; set; }

    public byte[] LegalNameEnc { get; set; } = null!;

    public byte[] IdNumberEnc { get; set; } = null!;

    public string IdDocumentKey { get; set; } = null!;

    public string Status { get; set; } = null!;

    public Guid? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string? DecisionReason { get; set; }

    public DateTime? RetentionUntil { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? ReviewedByNavigation { get; set; }

    public virtual SellerProfile Seller { get; set; } = null!;
}
