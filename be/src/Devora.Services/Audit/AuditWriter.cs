using System.Text.Json;
using System.Text.Json.Nodes;
using Devora.Data.Entities;
using Devora.Repositories.Audit;
using Devora.Services.Security;

namespace Devora.Services.Audit;

public class AuditWriter(
    IAuditEventRepository auditEventRepository,
    IFieldEncryptor fieldEncryptor,
    TimeProvider timeProvider) : IAuditWriter
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public void Write(AuditEntry entry)
    {
        var auditEvent = new AuditEvent
        {
            Id = Guid.NewGuid(),
            ActorId = entry.ActorId,
            ActorRole = entry.ActorRole,
            Action = entry.Action,
            EntityType = entry.EntityType,
            EntityId = entry.EntityId,
            IpEnc = EncryptIpAddress(entry.IpAddress),
            Data = SerializeData(entry.Data),
            CreatedAt = timeProvider.GetUtcNow().UtcDateTime
        };

        auditEventRepository.Add(auditEvent);
    }

    private byte[]? EncryptIpAddress(string? ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            return null;
        }

        return fieldEncryptor.Encrypt(ipAddress);
    }

    private static string? SerializeData(object? data)
    {
        if (data is null)
        {
            return null;
        }

        JsonNode? jsonData = JsonSerializer.SerializeToNode(data, SerializerOptions);
        SensitiveAuditDataGuard.EnsureNoSensitiveFields(jsonData);

        return jsonData?.ToJsonString(SerializerOptions);
    }
}
