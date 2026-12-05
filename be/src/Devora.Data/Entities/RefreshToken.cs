using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class RefreshToken
{
    public Guid Id { get; set; }

    public Guid SessionId { get; set; }

    public byte[] TokenHash { get; set; } = null!;

    public Guid? ParentTokenId { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? ConsumedAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual RefreshToken? InverseParentToken { get; set; }

    public virtual RefreshToken? ParentToken { get; set; }

    public virtual UserSession Session { get; set; } = null!;
}
