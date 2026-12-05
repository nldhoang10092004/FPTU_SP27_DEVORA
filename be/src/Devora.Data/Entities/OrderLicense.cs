using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class OrderLicense
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public string LicenseKey { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? RevokedAt { get; set; }

    public string? RevokedReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
