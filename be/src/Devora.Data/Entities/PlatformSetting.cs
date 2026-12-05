using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class PlatformSetting
{
    public string Key { get; set; } = null!;

    public string Value { get; set; } = null!;

    public string ValueType { get; set; } = null!;

    public string? Description { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual User? UpdatedByNavigation { get; set; }
}
