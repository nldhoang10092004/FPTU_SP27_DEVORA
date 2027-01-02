using Devora.Data;
using Devora.Data.Entities;

namespace Devora.Repositories.Audit;

public class AuditEventRepository(DevoraDbContext dbContext) : IAuditEventRepository
{
    public void Add(AuditEvent auditEvent)
    {
        dbContext.AuditEvents.Add(auditEvent);
    }
}
