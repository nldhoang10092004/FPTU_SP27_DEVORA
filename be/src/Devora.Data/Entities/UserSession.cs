using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class UserSession
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid SecurityStamp { get; set; }

    public string ClientType { get; set; } = null!;

    public string? DeviceName { get; set; }

    public string? UserAgent { get; set; }

    public byte[]? IpEnc { get; set; }

    public DateTime LastSeenAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public string? RevokeReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual RefreshToken? RefreshToken { get; set; }

    public virtual User User { get; set; } = null!;
}
