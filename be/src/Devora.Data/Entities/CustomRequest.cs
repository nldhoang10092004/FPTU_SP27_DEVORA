using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class CustomRequest
{
    public Guid Id { get; set; }

    public Guid BuyerId { get; set; }

    public Guid? CategoryId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Scope { get; set; } = null!;

    public string Deliverables { get; set; } = null!;

    public string AcceptanceCriteria { get; set; } = null!;

    public long BudgetMin { get; set; }

    public long BudgetMax { get; set; }

    public string Currency { get; set; } = null!;

    public DateTime ClosesAt { get; set; }

    public string Status { get; set; } = null!;

    public Guid? AiDraftId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual AiRequestDraft? AiDraft { get; set; }

    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();

    public virtual User Buyer { get; set; } = null!;

    public virtual Category? Category { get; set; }

    public virtual ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
}
