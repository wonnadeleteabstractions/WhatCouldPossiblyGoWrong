using Microsoft.EntityFrameworkCore;

namespace WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     DbContext for RegistryService.
/// </summary>
public sealed class RegistryDbContext(
    DbContextOptions<RegistryDbContext> options)
    : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.Configure(modelBuilder);
    }
}