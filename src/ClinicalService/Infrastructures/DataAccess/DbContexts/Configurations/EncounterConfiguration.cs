using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Encounter"/> for db.
/// </summary>
public sealed class EncounterConfiguration : IEntityTypeConfiguration<Encounter>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Encounter> builder)
    {
        builder.ToTable("Encounters");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => EncounterId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            e => e.PatientId);

        builder.ComplexValue(
            e => e.DoctorId);

        builder.ComplexValue(
            e => e.FacilityId);

        builder.OptionalComplexValue(
            e => e.ReferralId);

        builder.OptionalComplexValue(
            e => e.CaseName,
            CaseName.MaxLength);

        builder.OptionalComplexValue(
            e => e.Complaints,
            Complaints.MaxLength);

        builder.OptionalComplexValue(
            e => e.Notes,
            ClinicalNotes.MaxLength);

        builder.OptionalComplexValue(
            e => e.Vitals,
            VitalSigns.MaxLength);

        builder.ComplexValue(
            e => e.StartedAt);

        builder.OptionalComplexValue(
            e => e.FinishedAt);

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(e => e.PrimaryDiagnosis);

        builder.HasMany(e => e.Diagnoses)
            .WithOne()
            .HasForeignKey("EncounterId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Navigation(e => e.Diagnoses)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.UseOptimisticConcurrency();

        builder
            .HasIndex(e => new
            {
                Patient = e.PatientId.Value,
                Started = e.StartedAt.Value
            })
            .IsDescending(false, true)
            .HasDatabaseName("IX_Encounters_PatientId_StartedAt");

        builder
            .HasIndex(e => new
            {
                Doctor = e.DoctorId.Value,
                Started = e.StartedAt.Value
            })
            .IsDescending(false, true)
            .HasDatabaseName("IX_Encounters_DoctorId_StartedAt");
    }
}