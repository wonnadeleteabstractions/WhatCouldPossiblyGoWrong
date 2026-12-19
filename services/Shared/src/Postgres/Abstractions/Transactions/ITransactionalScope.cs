using Microsoft.EntityFrameworkCore.Storage;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;

/// <summary>
///     Manages the transactional boundary for the current unit of work.
/// </summary>
public interface ITransactionalScope
{
    /// <summary>
    ///     How commands bound to this scope are wrapped.
    /// </summary>
    TransactionMode Mode { get; }

    /// <summary>
    ///     Indicates whether a transaction is currently.
    /// </summary>
    bool HasActiveTransaction { get; }

    /// <summary>
    ///     Begins a new database transaction, or returns a wrapper over the already-active one.
    /// </summary>
    Task<ITransaction> BeginTransactionAsync(CancellationToken cancellationToken);

    /// <summary>
    ///     Creates the execution strategy.
    /// </summary>
    IExecutionStrategy CreateExecutionStrategy();

    /// <summary>
    ///     Saves pending changes.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    ///     Stops tracking every entity, including outbox messages.
    /// </summary>
    void ClearTrackedChanges();
}