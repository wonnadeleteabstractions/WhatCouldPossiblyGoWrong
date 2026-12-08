using System.Reflection;

namespace WhatCouldPossiblyGoWrong.Shared.Cqs.Registration.Configuration;

/// <summary>
///     Configuration options for registering CQS handlers.
/// </summary>
public sealed class CqsOptions
{
    /// <summary>
    ///     Assembly containing CQS handlers to register.
    /// </summary>
    internal Assembly? Assembly { get; private set; }

    /// <summary>
    ///     Indicates whether logging behavior is enabled in the pipeline.
    /// </summary>
    internal bool LoggingEnabled { get; private set; }

    /// <summary>
    ///     Indicates whether performance behavior is enabled in the pipeline.
    /// </summary>
    internal bool PerformanceEnabled { get; private set; }

    /// <summary>
    ///     Indicates whether caching behavior is enabled in the pipeline.
    /// </summary>
    internal bool CachingEnabled { get; private set; }

    /// <summary>
    ///     Indicates whether validation behavior is enabled in the pipeline.
    /// </summary>
    internal bool ValidationEnabled { get; private set; }

    /// <summary>
    ///     Indicates whether authorization behavior is used.
    /// </summary>
    internal bool AuthorizationEnabled { get; private set; }

    /// <summary>
    ///     Indicates whether commands run inside the unit of work of their module.
    /// </summary>
    internal bool TransactionsEnabled { get; private set; }

    /// <summary>
    ///     Specifies the assembly to scan for CQS handlers.
    /// </summary>
    public CqsOptions FromAssembly(Assembly? assembly)
    {
        Assembly = assembly;
        return this;
    }

    /// <summary>
    ///     Specifies the assembly to scan for CQS handlers based on a marker type.
    /// </summary>
    public CqsOptions FromAssembly<TMarker>()
    {
        Assembly = typeof(TMarker).Assembly;
        return this;
    }

    /// <summary>
    ///     Enables logging behavior in the CQS pipeline.
    /// </summary>
    public CqsOptions UseLogging()
    {
        LoggingEnabled = true;
        return this;
    }

    /// <summary>
    ///     Enables performance tracking behavior in the CQS pipeline.
    /// </summary>
    public CqsOptions UsePerformanceTracking()
    {
        PerformanceEnabled = true;
        return this;
    }

    /// <summary>
    ///     Enables caching behavior in the CQS pipeline.
    /// </summary>
    public CqsOptions UseCaching()
    {
        CachingEnabled = true;
        return this;
    }

    /// <summary>
    ///     Enables validation behavior in the CQS pipeline.
    /// </summary>
    public CqsOptions UseValidation()
    {
        ValidationEnabled = true;
        return this;
    }

    /// <summary>
    ///     Enables authorization behavior in the CQS pipeline.
    /// </summary>
    public CqsOptions UseAuthorization()
    {
        AuthorizationEnabled = true;
        return this;
    }

    /// <summary>
    ///     Runs commands inside the unit of work of their module. The module must register
    ///     an <c>ITransactionalScope</c> keyed by its handlers assembly (see <c>AddTransactionalScope</c>).
    /// </summary>
    public CqsOptions UseTransactions()
    {
        TransactionsEnabled = true;
        return this;
    }

    /// <summary>
    ///     Enables all available pipeline behaviors at once.
    /// </summary>
    public CqsOptions UseAllBehaviors()
    {
        return UseAuthorization()
            .UseValidation()
            .UseLogging()
            .UsePerformanceTracking()
            .UseCaching();
    }
}