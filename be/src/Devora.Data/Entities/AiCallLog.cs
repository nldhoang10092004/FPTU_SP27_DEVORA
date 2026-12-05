using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class AiCallLog
{
    public Guid Id { get; set; }

    public string Feature { get; set; } = null!;

    public Guid? UserId { get; set; }

    public string Provider { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int? PromptTokens { get; set; }

    public int? CompletionTokens { get; set; }

    public int LatencyMs { get; set; }

    public string Status { get; set; } = null!;

    public string? Error { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User? User { get; set; }
}
