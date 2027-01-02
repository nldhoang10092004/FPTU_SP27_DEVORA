using Devora.Data.Entities;

namespace Devora.Repositories.Audit;

/// <summary>Audit events are append-only, so this repository has no update or delete.</summary>
public interface IAuditEventRepository
{
    /// <summary>Prepares the event. It is stored when the unit of work saves.</summary>
    void Add(AuditEvent auditEvent);
}
