using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="NotificationDelivery"/> for db.
/// </summary>
public sealed class NotificationDeliveryNotification : IEntityTypeConfiguration<NotificationDelivery>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<NotificationDelivery> builder)
    {
        builder.ToTable("NotificationDeliveries");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => NotificationDeliveryId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            d => d.NotificationId);

        builder.OptionalComplexValue(
            d => d.ExternalMessageId,
            ExternalMessageId.MaxLength);

        builder.OptionalComplexValue(
            d => d.DestinationAddress,
            DeliveryDestination.MaxLength);

        builder.OptionalComplexValue(
            d => d.LastErrorMessage,
            DeliveryErrorMessage.MaxLength);

        builder.ComplexValue(
            d => d.CreatedAt);

        builder.OptionalComplexValue(
            d => d.LastAttemptedAt);

        builder.OptionalComplexValue(
            d => d.DeliveredAt);

        builder.OptionalComplexValue(
            d => d.FailedAt);

        builder.Property(d => d.Channel)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(d => d.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder
            .HasIndex(d => d.NotificationId.Value)
            .HasDatabaseName("IX_NotificationDeliveries_NotificationId");

        builder
            .HasIndex(d => d.CreatedAt.Value)
            .HasFilter("\"Status\" = 'Pending'")
            .HasDatabaseName("IX_NotificationDeliveries_Pending");
    }
}