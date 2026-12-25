using Microsoft.EntityFrameworkCore;

namespace WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     DbContext for ReportService.
/// </summary>
public sealed class ReportDbContext(
    DbContextOptions<ReportDbContext> options)
    : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.Configure(modelBuilder);
    }
}