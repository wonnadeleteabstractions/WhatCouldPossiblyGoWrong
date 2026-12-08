using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WhatCouldPossiblyGoWrong.Shared.Common.Exceptions.Client;
using WhatCouldPossiblyGoWrong.Shared.Cqs.Contracts.Commands;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;

namespace WhatCouldPossiblyGoWrong.Shared.Cqs.Behaviors;

public sealed class TransactionalBehavior<TRequest, TResponse>(
    IServiceProvider serviceProvider)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IBaseCommand
{
    private const string ConcurrencyConflictMessage =
        "The resource was changed by another operation. Reload it and try again.";

    /// <inheritdoc/>
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var transactionalScope = serviceProvider.GetKeyedService<ITransactionalScope>(typeof(TRequest).Assembly);

        if (transactionalScope is null)
        {
            return await next(cancellationToken);
        }

        try
        {
            return transactionalScope.Mode is TransactionMode.SaveChanges || transactionalScope.HasActiveTransaction
                ? await SaveAfterAsync(transactionalScope, next, cancellationToken)
                : await ExecuteInTransactionAsync(transactionalScope, next, cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(ConcurrencyConflictMessage);
        }
    }

    private static async Task<TResponse> SaveAfterAsync(
        ITransactionalScope transactionalScope,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next(cancellationToken);
        await transactionalScope.SaveChangesAsync(cancellationToken);

        return response;
    }

    private static async Task<TResponse> ExecuteInTransactionAsync(
        ITransactionalScope transactionalScope,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var executionStrategy = transactionalScope.CreateExecutionStrategy();
        var attempt = 0;

        return await executionStrategy.ExecuteAsync(async () =>
        {
            if (attempt++ > 0)
            {
                transactionalScope.ClearTrackedChanges();
            }

            await using var transaction = await transactionalScope.BeginTransactionAsync(cancellationToken);

            try
            {
                var response = await next(cancellationToken);

                await transactionalScope.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return response;
            }
            catch
            {
                if (transaction.IsActive)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                }

                throw;
            }
        });
    }
}