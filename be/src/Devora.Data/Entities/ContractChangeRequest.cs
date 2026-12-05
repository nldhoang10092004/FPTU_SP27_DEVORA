using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ContractChangeRequest
{
    public Guid Id { get; set; }

    public Guid ContractId { get; set; }

    public Guid RequestedBy { get; set; }

    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? RespondedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Contract Contract { get; set; } = null!;

    public virtual User RequestedByNavigation { get; set; } = null!;
}
