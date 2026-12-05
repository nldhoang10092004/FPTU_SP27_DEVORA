using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class ProductEmbedding
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid? VersionId { get; set; }

    public string Model { get; set; } = null!;

    public int ChunkNo { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual ProductVersion? Version { get; set; }
}
