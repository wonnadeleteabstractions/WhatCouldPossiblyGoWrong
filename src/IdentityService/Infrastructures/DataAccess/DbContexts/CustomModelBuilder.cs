using MassTransit;
using Microsoft.EntityFrameworkCore;
using WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.DbContexts.Configurations;

namespace WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     Centralizes model-building for <see cref="IdentityDbContext"/>.
/// </summary>
public static class CustomModelBuilder
{
    /// <summary>
    ///     Applies all entity type configurations.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfiguration(new UserConfiguration());

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}
