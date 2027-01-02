namespace Devora.Services.Audit;

/// <summary>Values allowed by ck_audit_events_actor_role.</summary>
public static class AuditActorRoles
{
    public const string Buyer = "BUYER";
    public const string Seller = "SELLER";
    public const string Admin = "ADMIN";

    /// <summary>Background jobs and other work without a signed-in user.</summary>
    public const string System = "SYSTEM";
}
