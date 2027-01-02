using Devora.Data;
using Devora.Data.Entities;
using Devora.IntegrationTests.Infrastructure;
using Devora.Repositories.Common;
using Devora.Services.Audit;
using Devora.Services.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Devora.IntegrationTests.Audit;

[Collection(ApiCollection.Name)]
public class AuditWriterTests(DevoraApiFactory factory)
{
    private const string IpAddress = "203.0.113.10";

    [Fact]
    public async Task Event_is_saved_together_with_the_business_change()
    {
        var category = CreateCategory();
        await SaveCategoryWithAuditEventAsync(category, commit: true);

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();
        var auditEvent = await dbContext.AuditEvents.SingleAsync(item => item.EntityId == category.Id.ToString());

        Assert.True(await dbContext.Categories.AnyAsync(item => item.Id == category.Id));
        Assert.Equal("CATEGORY.CREATED", auditEvent.Action);
        Assert.Equal("categories", auditEvent.EntityType);
        Assert.Equal(AuditActorRoles.System, auditEvent.ActorRole);
        Assert.Contains(category.Slug, auditEvent.Data);
    }

    [Fact]
    public async Task Ip_address_is_stored_encrypted()
    {
        var category = CreateCategory();
        await SaveCategoryWithAuditEventAsync(category, commit: true);

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();
        var fieldEncryptor = scope.ServiceProvider.GetRequiredService<IFieldEncryptor>();
        var auditEvent = await dbContext.AuditEvents.SingleAsync(item => item.EntityId == category.Id.ToString());

        Assert.NotNull(auditEvent.IpEnc);
        Assert.DoesNotContain(IpAddress, System.Text.Encoding.UTF8.GetString(auditEvent.IpEnc));
        Assert.Equal(IpAddress, fieldEncryptor.Decrypt(auditEvent.IpEnc));
    }

    [Fact]
    public async Task Rolled_back_change_leaves_no_event()
    {
        var category = CreateCategory();
        await SaveCategoryWithAuditEventAsync(category, commit: false);

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();

        Assert.False(await dbContext.Categories.AnyAsync(item => item.Id == category.Id));
        Assert.False(await dbContext.AuditEvents.AnyAsync(item => item.EntityId == category.Id.ToString()));
    }

    [Theory]
    [InlineData("UPDATE audit_events SET action = 'CHANGED' WHERE entity_id = {0}")]
    [InlineData("DELETE FROM audit_events WHERE entity_id = {0}")]
    public async Task Database_rejects_changes_to_saved_events(string sql)
    {
        var category = CreateCategory();
        await SaveCategoryWithAuditEventAsync(category, commit: true);

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();

        var exception = await Assert.ThrowsAsync<PostgresException>(
            () => dbContext.Database.ExecuteSqlRawAsync(sql, category.Id.ToString()));

        Assert.Contains("append-only", exception.MessageText);
    }

    private async Task SaveCategoryWithAuditEventAsync(Category category, bool commit)
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DevoraDbContext>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var auditWriter = scope.ServiceProvider.GetRequiredService<IAuditWriter>();

        await using var transaction = await unitOfWork.BeginTransactionAsync(CancellationToken.None);

        dbContext.Categories.Add(category);
        auditWriter.Write(new AuditEntry
        {
            Action = "CATEGORY.CREATED",
            EntityType = "categories",
            EntityId = category.Id.ToString(),
            ActorRole = AuditActorRoles.System,
            IpAddress = IpAddress,
            Data = new { category.Slug }
        });
        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        if (commit)
        {
            await transaction.CommitAsync(CancellationToken.None);
        }
    }

    private static Category CreateCategory()
    {
        var id = Guid.NewGuid();

        return new Category
        {
            Id = id,
            Name = $"Test category {id}",
            Slug = $"test-{id}",
            IsActive = true
        };
    }
}
