using Microsoft.EntityFrameworkCore;
using System.Data;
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
    public Task StartEffectAsync(
        Func<CancellationToken, Task> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken)
    {
        return StartEffectAsync<object?>(
            async token =>
            {
                await action(token);
                return null;
            },
            isolationLevel,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TResult> StartEffectAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken)
    {
        var strategy = DbContext.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async token =>
        {
            await using var transaction = await DbContext.Database.BeginTransactionAsync(
                isolationLevel,
                token);

            var result = await action(token);
            await DbContext.SaveChangesAsync(token);
            await transaction.CommitAsync(token);

            return result;
        }, cancellationToken);
    }
}