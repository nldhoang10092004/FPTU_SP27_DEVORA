using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class AiRequestDraft
{
    public Guid Id { get; set; }

    public Guid BuyerId { get; set; }

    public string InputMasked { get; set; } = null!;

    public string Output { get; set; } = null!;

    public string Provider { get; set; } = null!;

    public string Model { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User Buyer { get; set; } = null!;

    public virtual ICollection<CustomRequest> CustomRequests { get; set; } = new List<CustomRequest>();
}
