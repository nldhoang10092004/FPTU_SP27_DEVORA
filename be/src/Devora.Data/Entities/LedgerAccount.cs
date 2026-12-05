using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class LedgerAccount
{
    public Guid Id { get; set; }

    public string AccountType { get; set; } = null!;

    public Guid? OwnerUserId { get; set; }

    public string Currency { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();

    public virtual User? OwnerUser { get; set; }
}
