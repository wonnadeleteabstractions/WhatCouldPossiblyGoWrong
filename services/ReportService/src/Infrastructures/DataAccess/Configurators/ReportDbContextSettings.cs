using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Defines the settings for <see cref="DbContexts.ReportDbContext"/>.
/// </summary>
public sealed class ReportDbContextSettings
{
    public const string ConnectingStringName = "ReportServiceDb";

    /// <summary>
    ///     Applies defined settings.
    /// </summary>
    public void Apply(DbContextSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        settings
            .UseConnectionString(ConnectingStringName)
            .EnableVerboseDiagnostics(false);
    }
}