using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

/// <summary>
///     Provides configuration extensions for complex value objects.
/// </summary>
public static class ComplexValueExtensions
{
    /// <summary>
    ///     Configures a required value object as a complex property.
    /// </summary>
    public static EntityTypeBuilder<TEntity> ComplexValue<TEntity, TValueObject>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, TValueObject>> property,
        int? maxLength = null)
        where TEntity : class
        where TValueObject : struct, IValueObject
    {
        builder.ComplexProperty(property, complex => complex.Column(maxLength));
        return builder;
    }

    /// <summary>
    ///     Configures an optional value object as a complex property.
    /// </summary>
    public static EntityTypeBuilder<TEntity> OptionalComplexValue<TEntity, TValueObject>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, TValueObject?>> property,
        int? maxLength = null)
        where TEntity : class
        where TValueObject : struct, IValueObject
    {
        builder.ComplexProperty(property, complex => complex.Column(maxLength));
        return builder;
    }

    public static ComplexPropertyBuilder<T> Column<T>(
        this ComplexPropertyBuilder<T> builder,
        int? maxLength = null)
        where T : IValueObject
    {
        MapValue(builder, maxLength);
        return builder;
    }

    private static void MapValue(ComplexPropertyBuilder builder, int? maxLength)
    {
        var property = builder
            .Property(nameof(IValueObject<>.Value))
            .HasColumnName(builder.Metadata.Name)
            .IsRequired();

        if (maxLength is { } length)
        {
            property.HasMaxLength(length);
        }
    }
}