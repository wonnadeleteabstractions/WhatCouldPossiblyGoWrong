using Microsoft.EntityFrameworkCore;

namespace WhatCouldPossiblyGoWrong.BlobService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     DbContext for BlobService.
/// </summary>
public sealed class BlobDbContext(
    DbContextOptions<BlobDbContext> options)
    : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.Configure(modelBuilder);
    }
}