using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="MedicalCard"/> for db.
/// </summary>
public sealed class MedicalCardConfiguration : IEntityTypeConfiguration<MedicalCard>
{
    /// <summary>Name of the shadow foreign key that links card entries to their card.</summary>
    public const string ForeignKeyName = "MedicalCardId";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<MedicalCard> builder)
    {
        builder.ToTable("MedicalCards");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => MedicalCardId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            m => m.PatientId);

        builder.ComplexValue(
            m => m.CreatedAt);

        builder.Property(m => m.BloodType)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(m => m.HasCriticalAllergies);

        builder.HasMany(m => m.Allergies)
            .WithOne()
            .HasForeignKey(ForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Vaccinations)
            .WithOne()
            .HasForeignKey(ForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.AccessGrants)
            .WithOne()
            .HasForeignKey(ForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Navigation(m => m.Allergies)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder
            .Navigation(m => m.Vaccinations)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder
            .Navigation(m => m.AccessGrants)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.UseOptimisticConcurrency();

        builder
            .HasIndex(m => m.PatientId.Value)
            .IsUnique()
            .HasDatabaseName("UX_MedicalCards_PatientId");
    }
}