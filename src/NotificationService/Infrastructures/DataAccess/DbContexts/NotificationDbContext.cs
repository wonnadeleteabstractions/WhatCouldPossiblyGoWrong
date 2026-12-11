using Microsoft.EntityFrameworkCore;

namespace WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     DbContext for NotificationService.
/// </summary>
public sealed class NotificationDbContext(
    DbContextOptions<NotificationDbContext> options)
    : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.Configure(modelBuilder);
    }
}