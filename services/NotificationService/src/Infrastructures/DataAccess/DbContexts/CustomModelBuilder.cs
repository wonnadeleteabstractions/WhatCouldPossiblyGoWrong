using MassTransit;
using Microsoft.EntityFrameworkCore;
using WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.DbContexts.Configurations;

namespace WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     Centralizes model-building for <see cref="NotificationDbContext"/>.
/// </summary>
public static class CustomModelBuilder
{
    /// <summary>
    ///     Applies all entity type configurations.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfiguration(new NotificationConfiguration())
            .ApplyConfiguration(new NotificationDeliveryNotification());

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}