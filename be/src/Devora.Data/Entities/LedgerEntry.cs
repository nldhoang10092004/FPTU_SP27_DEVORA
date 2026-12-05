using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class LedgerEntry
{
    public Guid Id { get; set; }

    public Guid TransactionId { get; set; }

    public Guid AccountId { get; set; }

    public long Amount { get; set; }

    public string Currency { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual LedgerAccount Account { get; set; } = null!;

    public virtual LedgerTransaction Transaction { get; set; } = null!;
}
