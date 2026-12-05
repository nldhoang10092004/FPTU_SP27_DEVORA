using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class SupportTicket
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public Guid RequesterId { get; set; }

    public string Category { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public Guid? OrderId { get; set; }

    public Guid? ProductId { get; set; }

    public Guid? AssignedAdminId { get; set; }

    public DateTime? ClosedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? AssignedAdmin { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Product? Product { get; set; }

    public virtual User Requester { get; set; } = null!;

    public virtual ICollection<SupportTicketMessage> SupportTicketMessages { get; set; } = new List<SupportTicketMessage>();
}
