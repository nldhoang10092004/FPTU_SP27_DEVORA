using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ModerationCase
{
    public Guid Id { get; set; }

    public string TargetType { get; set; } = null!;

    public Guid TargetId { get; set; }

    public string Source { get; set; } = null!;

    public Guid? ReportId { get; set; }

    public string? RuleCode { get; set; }

    public string Status { get; set; } = null!;

    public Guid? AssignedAdminId { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? AssignedAdmin { get; set; }

    public virtual ModerationAppeal? ModerationAppeal { get; set; }

    public virtual ICollection<ModerationDecision> ModerationDecisions { get; set; } = new List<ModerationDecision>();

    public virtual Report? Report { get; set; }
}
