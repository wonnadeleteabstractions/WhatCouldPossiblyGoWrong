using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.NotificationService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.NotificationService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Notification"/> for db.
/// </summary>
public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => NotificationId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            n => n.RecipientUserId);

        builder.ComplexValue(
            n => n.SourceId);

        builder.ComplexValue(
            n => n.SourceType,
            NotificationSourceType.MaxLength);

        builder.ComplexValue(
            n => n.TemplateKey,
            NotificationTemplateKey.MaxLength);

        builder.ComplexValue(
            n => n.Title,
            NotificationTitle.MaxLength);

        builder.ComplexValue(
            n => n.Content,
            NotificationContent.MaxLength);

        builder.OptionalComplexValue(
            n => n.Link,
            NotificationLink.MaxLength);

        builder.ComplexValue(
            n => n.CreatedAt);

        builder.ComplexValue(
            n => n.ExpiresAt);

        builder.OptionalComplexValue(
            n => n.ReadAt);

        builder.OptionalComplexValue(
            n => n.DismissedAt);

        builder.OptionalComplexValue(
            n => n.DeletedAt);

        builder.Property(n => n.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(n => n.Severity)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(n => n.Data)
            .HasColumnType("jsonb")
            .HasConversion(
                data => JsonSerializer.Serialize(data, JsonOptions),
                json => JsonSerializer.Deserialize<Dictionary<string, string>>(json, JsonOptions)!,
                new ValueComparer<IReadOnlyDictionary<string, string>>(
                    (left, right) => ReferenceEquals(left, right)
                        || (left != null && right != null
                            && left.Count == right.Count
                            && !left.Except(right).Any()),
                    data => data.Aggregate(0, (hash, pair) => hash ^ HashCode.Combine(pair.Key, pair.Value)),
                    data => new Dictionary<string, string>(data)));

        builder
            .HasIndex(n => new
            {
                Recipient = n.RecipientUserId.Value,
                Source = n.SourceId.Value
            })
           .IsUnique()
           .HasDatabaseName("UX_Notifications_RecipientUserId_SourceId");

        builder
            .HasIndex(n => new
            {
                Recipient = n.RecipientUserId.Value,
                Created = n.CreatedAt.Value
            })
            .IsDescending(false, true)
            .HasDatabaseName("IX_Notifications_RecipientUserId_CreatedAt");

        builder
            .HasIndex(n => new
            { 
                Recipient = n.RecipientUserId.Value,
                Created = n.CreatedAt.Value
            })
            .IsDescending(false, true)
            .HasFilter("\"ReadAt\" IS NULL")
            .HasDatabaseName("IX_Notifications_RecipientUserId_CreatedAt_Unread");
    }
}