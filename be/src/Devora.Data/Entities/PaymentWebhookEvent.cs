using System;
using System.Collections.Generic;

namespace Devora.Data.Entities;

public partial class PaymentWebhookEvent
{
    public Guid Id { get; set; }

    public string Provider { get; set; } = null!;

    public string ProviderTxnId { get; set; } = null!;

    public string RawPayload { get; set; } = null!;

    public bool SignatureValid { get; set; }

    public string Outcome { get; set; } = null!;

    public string? Error { get; set; }

    public Guid? PaymentAttemptId { get; set; }

    public DateTime ReceivedAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public virtual PaymentAttempt? PaymentAttempt { get; set; }
}
