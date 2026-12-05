using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class FileScanResult
{
    public Guid Id { get; set; }

    public Guid FileId { get; set; }

    public string Engine { get; set; } = null!;

    public string Result { get; set; } = null!;

    public string? Signature { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual StoredFile File { get; set; } = null!;
}
