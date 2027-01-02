using Devora.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Devora.Repositories.Common;

public class UnitOfWork(DevoraDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, out var constraintName))
        {
            throw new UniqueConstraintViolationException(constraintName, exception);
        }
    }

    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        return new UnitOfWorkTransaction(transaction);
    }

    private static bool IsUniqueViolation(DbUpdateException exception, out string constraintName)
    {
        constraintName = string.Empty;

        if (exception.InnerException is not PostgresException postgresException
            || postgresException.SqlState != PostgresErrorCodes.UniqueViolation)
        {
            return false;
        }

        constraintName = postgresException.ConstraintName ?? string.Empty;
        return true;
    }
}
