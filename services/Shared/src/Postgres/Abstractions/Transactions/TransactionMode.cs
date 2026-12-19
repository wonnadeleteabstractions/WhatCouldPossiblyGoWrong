namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Abstractions.Transactions;

/// <summary>
///     Defines how a command of a module is wrapped by the unit of work.
/// </summary>
public enum TransactionMode
{
    Transaction,
    SaveChanges
}