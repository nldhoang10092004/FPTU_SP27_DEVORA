using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class StoredFile
{
    public Guid Id { get; set; }

    public Guid UploadedBy { get; set; }

    public string Purpose { get; set; } = null!;

    public string StorageKey { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long SizeBytes { get; set; }

    public string Sha256 { get; set; } = null!;

    public string ScanStatus { get; set; } = null!;

    public DateTime? ScannedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<DownloadEvent> DownloadEvents { get; set; } = new List<DownloadEvent>();

    public virtual ICollection<FileScanResult> FileScanResults { get; set; } = new List<FileScanResult>();

    public virtual User UploadedByNavigation { get; set; } = null!;

    public virtual ICollection<MilestoneDelivery> Deliveries { get; set; } = new List<MilestoneDelivery>();

    public virtual ICollection<ProductVersion> Versions { get; set; } = new List<ProductVersion>();
}
