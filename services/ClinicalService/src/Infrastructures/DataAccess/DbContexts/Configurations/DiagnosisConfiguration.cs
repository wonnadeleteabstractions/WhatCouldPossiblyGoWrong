using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Diagnosis"/> for db.
/// </summary>
public sealed class DiagnosisConfiguration : IEntityTypeConfiguration<Diagnosis>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Diagnosis> builder)
    {
        builder.ToTable("Diagnoses");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => DiagnosisId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            d => d.Icd10Code,
            Icd10Code.MaxLength);

        builder.ComplexValue(
            d => d.Name,
            DiagnosisName.MaxLength);

        builder.ComplexValue(
            d => d.CreatedAt);

        builder.Property(d => d.IsPrimary);

        builder.Property(d => d.Certainty)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(d => d.IsRefuted);
    }
}