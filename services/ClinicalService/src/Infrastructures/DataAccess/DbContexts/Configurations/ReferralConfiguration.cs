using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Referral"/> for db.
/// </summary>
public sealed class ReferralConfiguration : IEntityTypeConfiguration<Referral>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Referral> builder)
    {
        builder.ToTable("Referrals");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => ReferralId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            r => r.PatientId);

        builder.ComplexValue(
            r => r.IssuedByDoctorId);

        builder.ComplexValue(
            r => r.Speciality,
            Speciality.MaxLength);

        builder.ComplexValue(
            r => r.Reason,
            ReferralReason.MaxLength);

        builder.ComplexValue(
            r => r.IssuedAt);

        builder.ComplexValue(
            r => r.ValidUntil);

        builder.OptionalComplexValue(
            r => r.UsedInEncounterId);

        builder.OptionalComplexValue(
            r => r.UsedAt);

        builder.Property(r => r.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.UseOptimisticConcurrency();

        builder
            .HasIndex(r => new
            {
                Patient = r.PatientId.Value,
                Issued = r.IssuedAt.Value
            })
            .IsDescending(false, true)
            .HasDatabaseName("IX_Referrals_PatientId_IssuedAt");
    }
}