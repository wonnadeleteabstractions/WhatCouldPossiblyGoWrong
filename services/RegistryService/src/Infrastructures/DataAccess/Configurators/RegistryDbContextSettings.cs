using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Defines the settings for <see cref="DbContexts.RegistryDbContext"/>.
/// </summary>
public sealed class RegistryDbContextSettings
{
    public const string ConnectingStringName = "RegistryServiceDb";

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