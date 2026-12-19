using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations.Enums;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

/// <summary>
///     Provides a fluent, provider-agnostic set of settings used to configure a DbContext.
/// </summary>
public sealed class DbContextSettings
{
    /// <summary>
    ///     Database connection string name.
    /// </summary>
    public string ConnectionString { get; private set; } = string.Empty;

    /// <summary>
    ///    Maximum time that a database command is allowed to execute before timing out.
    /// </summary>
    public int CommandTimeout { get; private set; } = 30;

    /// <summary>
    ///     Maximum number of SQL statements sent to the database in a single round-trip during.
    /// </summary>
    public int MaxBatchSize { get; private set; } = 128;

    /// <summary>
    ///     Maximum delay between retries when a database operation fails.
    /// </summary>
    public TimeSpan MaxRetryDelay { get; private set; } = TimeSpan.FromSeconds(10);

    /// <summary>
    ///     Maximum number of retry attempts for transient database failures.
    /// </summary>
    public int MaxRetryCount { get; private set; } = 5;

    /// <summary>
    ///     Minimum execution time required for a query to be considered slow. 
    /// </summary>
    public TimeSpan SlowQueryThreshold { get; private set; } = TimeSpan.FromMilliseconds(400);

    /// <summary>
    ///     Indicates whether sensitive data logging should be enabled.
    ///     Dev stage: true; Prod stage: false.
    /// </summary>
    public bool SensitiveDataLogging { get; private set; }

    /// <summary>
    ///     Indicates whether detailed error messages should be enabled. 
    ///     Dev stage: true; Prod stage: false.
    /// </summary>
    public bool DetailedErrorsEnabled { get; private set; }

    /// <summary>
    ///    Specifies the naming convention for database objects.
    /// </summary>
    public DbNamingConvention NamingStyle { get; private set; } = DbNamingConvention.Default;

    /// <summary>
    ///    Sets the database connection string for the DbContext.
    /// </summary>
    /// <returns>The configured blueprint.</returns>
    public DbContextSettings UseConnectionString(string connectionString)
    {
        ConnectionString = connectionString;
        return this;
    }

    /// <summary>
    ///     Sets the command timeout for database operations in seconds.
    /// </summary>
    public DbContextSettings WithCommandTimeout(int commandTimeout)
    {
        CommandTimeout = commandTimeout;
        return this;
    }

    /// <summary>
    ///     Sets the maximum batch size for database operations.
    /// </summary>
    public DbContextSettings WithMaxBatchSize(int maxBatchSize)
    {
        MaxBatchSize = maxBatchSize;
        return this;
    }

    /// <summary>
    ///     Configures retry behavior for transient database failures, 
    ///     specifying the maximum delay between retries and the maximum number of retry attempts.
    /// </summary>
    public DbContextSettings WithRetryOnFailure(
        TimeSpan maxRetryDelay,
        int maxRetryCount)
    {
        MaxRetryDelay = maxRetryDelay;
        MaxRetryCount = maxRetryCount;

        return this;
    }

    /// <summary>
    ///     Sets the threshold for slow queries, 
    ///     specifying the minimum execution time required for a query to be considered slow.
    /// </summary>
    public DbContextSettings WithSlowQueryThreshold(TimeSpan slowQueryThreshold)
    {
        SlowQueryThreshold = slowQueryThreshold;
        return this;
    }

    /// <summary>
    ///     Enables or disables sensitive data logging for the DbContext,
    ///     allowing for more detailed logging of database operations.
    /// </summary>
    public DbContextSettings EnableSensitiveDataLogging(bool enableSensitiveDataLogging)
    {
        SensitiveDataLogging = enableSensitiveDataLogging;
        return this;
    }

    /// <summary>
    ///     Enables or disables detailed error messages for the DbContext, 
    ///     providing more information about database errors when they occur.
    /// </summary>
    public DbContextSettings EnableDetailedErrors(bool enableDetailedErrors)
    {
        DetailedErrorsEnabled = enableDetailedErrors;
        return this;
    }

    /// <summary>
    ///     Enables or disables verbose diagnostics for the DbContext.
    /// </summary>
    public DbContextSettings EnableVerboseDiagnostics(bool enableVerboseDiagnostics)
    {
        SensitiveDataLogging = enableVerboseDiagnostics;
        DetailedErrorsEnabled = enableVerboseDiagnostics;

        return this;
    }

    /// <summary>
    ///     Sets the naming convention for database objects.
    /// </summary>
    public DbContextSettings WithNamingStyle(DbNamingConvention namingStyle)
    {
        NamingStyle = namingStyle;
        return this;
    }
}