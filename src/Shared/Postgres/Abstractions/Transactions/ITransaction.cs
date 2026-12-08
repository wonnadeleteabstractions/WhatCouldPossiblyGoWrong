namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;

/// <summary>
///     Represents an active database transaction.
/// </summary>
public interface ITransaction : IAsyncDisposable
{
    /// <summary>
    ///     Uniquely identifies this transaction instance.
    /// </summary>
    Guid TransactionId { get; }

    /// <summary>
    ///     Indicates whether the transaction is still active.
    /// </summary>
    bool IsActive { get; }

    /// <summary>
    ///     Commits all changes made within this transaction to the database.
    /// </summary>
    Task CommitAsync(CancellationToken cancellationToken);

    /// <summary>
    ///     Discards all changes made within this transaction and reverts the database to its prior state.
    /// </summary>
    Task RollbackAsync(CancellationToken cancellationToken);
}