using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Milestone
{
    public Guid Id { get; set; }

    public Guid ContractId { get; set; }

    public int Seq { get; set; }

    public string Title { get; set; } = null!;

    public string Scope { get; set; } = null!;

    public string AcceptanceCriteria { get; set; } = null!;

    public long Amount { get; set; }

    public string Currency { get; set; } = null!;

    public DateTime DueAt { get; set; }

    public string Status { get; set; } = null!;

    public int RevisionsUsed { get; set; }

    public DateTime? BuyerAgreedAt { get; set; }

    public DateTime? SellerAgreedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Contract Contract { get; set; } = null!;

    public virtual ICollection<DownloadEvent> DownloadEvents { get; set; } = new List<DownloadEvent>();

    public virtual EscrowHold? EscrowHold { get; set; }

    public virtual ICollection<MilestoneDelivery> MilestoneDeliveries { get; set; } = new List<MilestoneDelivery>();

    public virtual ICollection<MilestoneRevisionRequest> MilestoneRevisionRequests { get; set; } = new List<MilestoneRevisionRequest>();

    public virtual PaymentAttempt? PaymentAttempt { get; set; }
}
