using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.Shared.Common.Domain;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

public static class ComplexValueExtensions
{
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