using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.BlobService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.BlobService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.BlobService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="StoredFile"/> for db.
/// </summary>
public sealed class StoredFileConfiguration : IEntityTypeConfiguration<StoredFile>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<StoredFile> builder)
    {
        builder.ToTable("StoredFiles");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => StoredFileId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            f => f.Bucket,
            BucketName.MaxLength);

        builder.ComplexValue(
            f => f.ObjectKey,
            ObjectKey.MaxByteLength);

        builder.ComplexValue(
            f => f.FileName,
            FileName.MaxLength);

        builder.ComplexValue(
            f => f.ContentType,
            ContentType.MaxLength);

        builder.ComplexValue(
            f => f.DeclaredSize);

        builder.OptionalComplexValue(
            f => f.ActualSize);

        builder.ComplexValue(
            f => f.OwnerService,
            OwnerService.MaxLength);

        builder.ComplexValue(
            f => f.UploadedBy);

        builder.ComplexValue(
            f => f.CreatedAt);

        builder.OptionalComplexValue(
            f => f.UploadedAt);

        builder.OptionalComplexValue(
            f => f.DeletedAt);

        builder.Property(f => f.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(f => f.IsAvailable);

        builder.UseOptimisticConcurrency();

        builder
            .HasIndex(f => new
            {
                Owner = f.OwnerService.Value,
                Created = f.CreatedAt.Value
            })
            .IsDescending(false, true)
            .HasDatabaseName("IX_StoredFiles_OwnerService_CreatedAt");
    }
}