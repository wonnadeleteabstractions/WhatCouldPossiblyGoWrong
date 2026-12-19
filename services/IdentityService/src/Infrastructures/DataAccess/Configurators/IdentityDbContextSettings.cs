using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Defines the settings for <see cref="DbContexts.IdentityDbContext"/>.
/// </summary>
public sealed class IdentityDbContextSettings
{
    public const string ConnectingStringName = "IdentityServiceDb";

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
