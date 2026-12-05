using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class OtpCode
{
    public Guid Id { get; set; }

    public Guid? UserId { get; set; }

    public string Target { get; set; } = null!;

    public string Purpose { get; set; } = null!;

    public string CodeHash { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public int Attempts { get; set; }

    public DateTime LastSentAt { get; set; }

    public DateTime? ConsumedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? User { get; set; }
}
