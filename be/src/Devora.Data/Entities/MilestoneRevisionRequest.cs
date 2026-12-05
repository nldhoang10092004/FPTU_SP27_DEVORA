using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class MilestoneRevisionRequest
{
    public Guid Id { get; set; }

    public Guid MilestoneId { get; set; }

    public Guid RequestedBy { get; set; }

    public string Note { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Milestone Milestone { get; set; } = null!;

    public virtual User RequestedByNavigation { get; set; } = null!;
}
