using System.Transactions;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;

/// <summary>
///     Manages transactions.
/// </summary>
public interface ITransactionalManager
{
    /// <summary>
    ///     Starts a transaction.
    /// </summary>
    Task StartEffectAsync(
        Func<CancellationToken, Task> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Starts a transaction with result.
    /// </summary>
    Task<TResult> StartEffectAsync<TResult>
        (Func<CancellationToken, Task<TResult>> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken);
}