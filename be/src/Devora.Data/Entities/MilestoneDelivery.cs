using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class MilestoneDelivery
{
    public Guid Id { get; set; }

    public Guid MilestoneId { get; set; }

    public Guid DeliveredBy { get; set; }

    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User DeliveredByNavigation { get; set; } = null!;

    public virtual Milestone Milestone { get; set; } = null!;

    public virtual ICollection<StoredFile> Files { get; set; } = new List<StoredFile>();
}
