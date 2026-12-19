using Microsoft.EntityFrameworkCore;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts;

/// <summary>
///     DbContext for ClinicalService.
/// </summary>
public sealed class ClinicalDbContext(
    DbContextOptions<ClinicalDbContext> options)
    : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.Configure(modelBuilder);
    }
}