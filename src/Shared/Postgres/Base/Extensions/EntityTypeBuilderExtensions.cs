using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

/// <summary>
///     Shared conventions for entity type configurations.
/// </summary>
public static class EntityTypeBuilderExtensions
{
    public const string VersionPropertyName = "Version";

    /// <summary>
    ///     Enables optimistic concurrency through the mapped to a shadow <see cref="uint"/> row version.
    /// </summary>
    public static EntityTypeBuilder<TEntity> UseOptimisticConcurrency<TEntity>(
        this EntityTypeBuilder<TEntity> entityTypeBuilder)
        where TEntity : class
    {
        entityTypeBuilder.Property<uint>(VersionPropertyName)
            .IsRowVersion()
            .IsConcurrencyToken();

        return entityTypeBuilder;
    }
}