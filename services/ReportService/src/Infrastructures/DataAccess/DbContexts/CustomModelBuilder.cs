using MassTransit;
using Microsoft.EntityFrameworkCore;
using WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.DbContexts.Configurations;

namespace WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     Centralizes model-building for <see cref="ReportDbContext"/>.
/// </summary>
public static class CustomModelBuilder
{
    /// <summary>
    ///     Applies all entity type configurations.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfiguration(new ReportExportConfiguration());

        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}