using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Allergy"/> for db.
/// </summary>
public sealed class AllergyConfiguration : IEntityTypeConfiguration<Allergy>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Allergy> builder)
    {
        builder.ToTable("Allergies");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => AllergyId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            a => a.Substance,
            AllergySubstance.MaxLength);

        builder.ComplexValue(
            a => a.Reaction,
            AllergyReaction.MaxLength);

        builder.ComplexValue(
            a => a.RecordedByDoctorId);

        builder.ComplexValue(
            a => a.RecordedAt);

        builder.Property(a => a.IsCritical);

        builder.Property(a => a.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(a => a.IsActive);
    }
}