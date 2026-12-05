using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ModerationDecision
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }

    public Guid AdminId { get; set; }

    public string Action { get; set; } = null!;

    public string Reason { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User Admin { get; set; } = null!;

    public virtual ModerationCase Case { get; set; } = null!;
}
