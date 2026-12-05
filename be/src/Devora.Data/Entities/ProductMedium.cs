using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ProductMedium
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string Kind { get; set; } = null!;

    public string StorageKey { get; set; } = null!;

    public int Position { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}
