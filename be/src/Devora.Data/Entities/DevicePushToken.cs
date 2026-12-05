using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class DevicePushToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string ExpoToken { get; set; } = null!;

    public string Platform { get; set; } = null!;

    public DateTime LastSeenAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
