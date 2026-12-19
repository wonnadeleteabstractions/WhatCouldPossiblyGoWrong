using WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations;

namespace WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.Configurators;

/// <summary>
///     Defines the settings for <see cref="NotificationDbContext"/>.
/// </summary>
public sealed class NotificationDbContextSettings
{
    public const string ConnectingStringName = "NotificationServiceDb";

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