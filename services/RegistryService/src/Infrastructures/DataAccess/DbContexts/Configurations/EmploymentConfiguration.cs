using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Entities;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Employment"/> for db.
/// </summary>
public sealed class EmploymentConfiguration : IEntityTypeConfiguration<Employment>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Employment> builder)
    {
        builder.ToTable("Employments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => EmploymentId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            e => e.FacilityId);

        builder.ComplexValue(
            e => e.JobTitle,
            JobTitle.MaxLength);

        builder.ComplexProperty(e => e.Period, period =>
        {
            period.Property(p => p.StartsOn)
                .HasColumnName("StartsOn");

            period.Property(p => p.EndsOn)
                .HasColumnName("EndsOn");
        });

        builder
            .HasIndex(e => e.FacilityId.Value)
            .HasDatabaseName("IX_Employments_FacilityId");
    }
}