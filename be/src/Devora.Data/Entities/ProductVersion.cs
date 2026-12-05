using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ProductVersion
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public string VersionLabel { get; set; } = null!;

    public string? Changelog { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? ReleasedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Product Product { get; set; } = null!;

    public virtual ICollection<ProductEmbedding> ProductEmbeddings { get; set; } = new List<ProductEmbedding>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<StoredFile> Files { get; set; } = new List<StoredFile>();
}
