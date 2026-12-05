using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ProductComment
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid AuthorId { get; set; }

    public Guid? ParentId { get; set; }

    public string Body { get; set; } = null!;

    public bool IsSellerReply { get; set; }

    public bool IsHidden { get; set; }

    public string? HiddenReason { get; set; }

    public Guid? HiddenBy { get; set; }

    public DateTime? HiddenAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User Author { get; set; } = null!;

    public virtual User? HiddenByNavigation { get; set; }

    public virtual ICollection<ProductComment> InverseParent { get; set; } = new List<ProductComment>();

    public virtual ProductComment? Parent { get; set; }

    public virtual Product Product { get; set; } = null!;
}
