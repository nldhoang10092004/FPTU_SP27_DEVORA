using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class DownloadEvent
{
    public Guid Id { get; set; }

    public Guid? OrderId { get; set; }

    public Guid? MilestoneId { get; set; }

    public Guid FileId { get; set; }

    public string FileSha256 { get; set; } = null!;

    public Guid UserId { get; set; }

    public byte[]? IpEnc { get; set; }

    public string? UserAgent { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual StoredFile File { get; set; } = null!;

    public virtual Milestone? Milestone { get; set; }

    public virtual Order? Order { get; set; }

    public virtual User User { get; set; } = null!;
}
