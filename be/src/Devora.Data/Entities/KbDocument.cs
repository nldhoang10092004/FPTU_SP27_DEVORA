using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class KbDocument
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public string? SourceUrl { get; set; }

    public string Body { get; set; } = null!;

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<KbChunk> KbChunks { get; set; } = new List<KbChunk>();
}
