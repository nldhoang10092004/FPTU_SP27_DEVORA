namespace Devora.Repositories.Common;

/// <summary>
/// Saves the changes that repositories prepared during one request or job.
/// Repositories only add or change entities; the service decides when to save.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Saves all prepared changes. Without an open transaction, one call is atomic.</summary>
    /// <exception cref="UniqueConstraintViolationException">A unique value already exists.</exception>
    Task SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Opens a transaction for work that locks rows or saves more than once.
    /// Disposing the transaction without committing rolls everything back.
    /// </summary>
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
}
