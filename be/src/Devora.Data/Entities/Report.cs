using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Report
{
    public Guid Id { get; set; }

    public Guid ReporterId { get; set; }

    public string TargetType { get; set; } = null!;

    public Guid TargetId { get; set; }

    public string Reason { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<ModerationCase> ModerationCases { get; set; } = new List<ModerationCase>();

    public virtual User Reporter { get; set; } = null!;
}
