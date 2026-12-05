using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class Review
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public short Rating { get; set; }

    public string? Comment { get; set; }

    public string? SellerReply { get; set; }

    public DateTime? SellerRepliedAt { get; set; }

    public bool IsHidden { get; set; }

    public string? HiddenReason { get; set; }

    public Guid? HiddenBy { get; set; }

    public DateTime? HiddenAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? HiddenByNavigation { get; set; }

    public virtual Order Order { get; set; } = null!;
}
