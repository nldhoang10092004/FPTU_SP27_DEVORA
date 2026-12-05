using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class SupportTicketMessage
{
    public Guid Id { get; set; }

    public Guid TicketId { get; set; }

    public Guid AuthorId { get; set; }

    public string Body { get; set; } = null!;

    public bool IsStaff { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User Author { get; set; } = null!;

    public virtual ICollection<SupportTicketAttachment> SupportTicketAttachments { get; set; } = new List<SupportTicketAttachment>();

    public virtual SupportTicket Ticket { get; set; } = null!;
}
