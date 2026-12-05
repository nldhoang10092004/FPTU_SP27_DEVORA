using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ModerationAppeal
{
    public Guid Id { get; set; }

    public Guid CaseId { get; set; }

    public Guid AppellantId { get; set; }

    public string Content { get; set; } = null!;

    public string Status { get; set; } = null!;

    public Guid? ResolvedBy { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public string? ResolutionNote { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Appellant { get; set; } = null!;

    public virtual ModerationCase Case { get; set; } = null!;

    public virtual User? ResolvedByNavigation { get; set; }
}
