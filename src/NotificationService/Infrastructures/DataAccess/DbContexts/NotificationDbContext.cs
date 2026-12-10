using Microsoft.EntityFrameworkCore;

namespace WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.Contexts;

public sealed class NotificationDbContext(
    DbContextOptions<NotificationDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}