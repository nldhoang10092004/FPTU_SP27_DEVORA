using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class DisputeEvidence
{
    public Guid Id { get; set; }

    public Guid DisputeId { get; set; }

    public Guid UploadedBy { get; set; }

    public string StorageKey { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long SizeBytes { get; set; }

    public string Sha256 { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Dispute Dispute { get; set; } = null!;

    public virtual User UploadedByNavigation { get; set; } = null!;
}
