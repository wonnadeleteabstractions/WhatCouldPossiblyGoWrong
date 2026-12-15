using Microsoft.EntityFrameworkCore;

namespace WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     DbContext for IdentityService.
/// </summary>
public sealed class IdentityDbContext(
    DbContextOptions<IdentityDbContext> options)
    : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.Configure(modelBuilder);
    }
}
