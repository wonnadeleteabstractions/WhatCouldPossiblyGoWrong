using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Vaccination"/> for db.
/// </summary>
public sealed class VaccinationConfiguration : IEntityTypeConfiguration<Vaccination>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Vaccination> builder)
    {
        builder.ToTable("Vaccinations");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => VaccinationId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            v => v.Vaccine,
            VaccineName.MaxLength);

        builder.ComplexValue(
            v => v.Dose);

        builder.ComplexValue(
            v => v.PerformerId);

        builder.ComplexValue(
            v => v.AdministeredAt);

        builder.ComplexValue(
            v => v.CreatedAt);

        builder.Property(v => v.IsEnteredInError);
    }
}