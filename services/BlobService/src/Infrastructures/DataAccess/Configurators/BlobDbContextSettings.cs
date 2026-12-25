using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.BlobService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Defines the settings for <see cref="DbContexts.BlobDbContext"/>.
/// </summary>
public sealed class BlobDbContextSettings
{
    public const string ConnectingStringName = "BlobServiceDb";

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