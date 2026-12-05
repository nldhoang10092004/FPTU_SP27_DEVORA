using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class KbChunk
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public int ChunkNo { get; set; }

    public string Content { get; set; } = null!;

    public string Model { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual KbDocument Document { get; set; } = null!;
}
