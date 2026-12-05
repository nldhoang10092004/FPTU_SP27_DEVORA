using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class DisputeMessage
{
    public Guid Id { get; set; }

    public Guid DisputeId { get; set; }

    public Guid SenderId { get; set; }

    public string Kind { get; set; } = null!;

    public string Body { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Dispute Dispute { get; set; } = null!;

    public virtual User Sender { get; set; } = null!;
}
