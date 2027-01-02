using Microsoft.EntityFrameworkCore.Storage;

namespace Devora.Repositories.Common;

/// <summary>Hides the EF Core transaction type from the service layer.</summary>
public class UnitOfWorkTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
{
    public Task CommitAsync(CancellationToken cancellationToken)
    {
        return transaction.CommitAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await transaction.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
