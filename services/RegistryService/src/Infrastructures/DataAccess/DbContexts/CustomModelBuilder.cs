using MassTransit;
using Microsoft.EntityFrameworkCore;
using WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.DbContexts.Configurations;

namespace WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     Centralizes model-building for <see cref="RegistryDbContext"/>.
/// </summary>
public static class CustomModelBuilder
{
    /// <summary>
    ///     Applies all entity type configurations.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfiguration(new FacilityConfiguration())
            .ApplyConfiguration(new PractitionerConfiguration())
            .ApplyConfiguration(new EmploymentConfiguration());

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}