using Microsoft.EntityFrameworkCore;
using System.Transactions;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres;

/// <summary>
///     A default implementation of Transactional manager.
/// </summary>
public sealed class DefaultTransactionalManager(
    DbContext dbContext) : ITransactionalManager
{
    public DbContext DbContext { get; } = dbContext;

    /// <inheritdoc />
    public async Task StartEffectAsync(
        Func<CancellationToken, Task> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken)
    {
        await using var transaction = await DbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await action(cancellationToken);
            await DbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<TResult> StartEffectAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken)
    {
        await using var transaction = await DbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await action(cancellationToken);
            await DbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}