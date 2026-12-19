using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Defines the settings for <see cref="DbContexts.ClinicalDbContext"/>.
/// </summary>
public sealed class ClinicalDbContextSettings
{
    public const string ConnectingStringName = "ClinicalServiceDb";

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