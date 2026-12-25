using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.ReportService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ReportService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.ReportService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="ReportExport"/> for db.
/// </summary>
public sealed class ReportExportConfiguration : IEntityTypeConfiguration<ReportExport>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ReportExport> builder)
    {
        builder.ToTable("ReportExports");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => ReportExportId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            e => e.PatientId);

        builder.ComplexValue(
            e => e.RequestedBy);

        builder.OptionalComplexValue(
            e => e.SubjectId);

        builder.ComplexProperty(
            e => e.Source,
            source => source
                .Column()
                .Property(s => s.Value)
                .HasColumnType("jsonb"));

        builder.OptionalComplexValue(
            e => e.FileId);

        builder.OptionalComplexValue(
            e => e.FailureReason,
            ReportFailureReason.MaxLength);

        builder.ComplexValue(
            e => e.RequestedAt);

        builder.OptionalComplexValue(
            e => e.CompletedAt);

        builder.Property(e => e.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(e => e.IsReady);

        builder.UseOptimisticConcurrency();

        builder
            .HasIndex(e => new
            {
                Patient = e.PatientId.Value,
                Requested = e.RequestedAt.Value
            })
            .IsDescending(false, true)
            .HasDatabaseName("IX_ReportExports_PatientId_RequestedAt");
    }
}