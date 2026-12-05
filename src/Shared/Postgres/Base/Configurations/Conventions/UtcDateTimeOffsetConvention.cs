using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace WhatCouldPossiblyGoWrong.Shared.Postgres.Configurations.Conventions;

/// <summary>
///     Converts every <see cref="DateTimeOffset"/> property to UTC 
///     before it is written or used as a query parameter.
/// </summary>
public sealed class UtcDateTimeOffsetConvention : IModelFinalizingConvention
{
    private static readonly ValueConverter<DateTimeOffset, DateTimeOffset> converter = new(
        value => value.ToUniversalTime(),
        value => value);

    /// <inheritdoc />
    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entityType in modelBuilder.Metadata.GetEntityTypes())
        {
            ApplyConvention(entityType);
        }
    }

    /// <summary>
    ///     Applies the convention to <see cref="DateTimeOffset"/> properties
    ///     on the specified convention type.
    /// </summary>
    private static void ApplyConvention(IConventionTypeBase conventionType)
    {
        foreach (var property in conventionType.GetDeclaredProperties())
        {
            if (IsDateTimeOffset(property.ClrType)
                && property.GetValueConverter() is null
                && property.GetProviderClrType() is null)
            {
                property.Builder.HasConversion(converter);
            }
        }

        foreach (var property in conventionType.GetComplexProperties())
        {
            ApplyConvention(property.ComplexType);
        }
    }

    private static bool IsDateTimeOffset(Type type) =>
        type == typeof(DateTimeOffset) || type == typeof(DateTimeOffset?);
}