namespace Devora.Services.Audit;

/// <summary>One action to record in the audit log.</summary>
public record AuditEntry
{
    /// <summary>Upper-case code such as "AUTH.SIGNED_IN".</summary>
    public required string Action { get; init; }

    /// <summary>Table or business object that the action changed, for example "users".</summary>
    public required string EntityType { get; init; }

    public string? EntityId { get; init; }

    /// <summary>The user who acted. Null for the system and for guests.</summary>
    public Guid? ActorId { get; init; }

    /// <summary>One of <see cref="AuditActorRoles"/>.</summary>
    public string? ActorRole { get; init; }

    /// <summary>Plain IP address. The writer encrypts it before it is stored.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Extra details stored as JSON. Passwords, OTP codes, tokens and ID numbers are rejected.</summary>
    public object? Data { get; init; }
}
