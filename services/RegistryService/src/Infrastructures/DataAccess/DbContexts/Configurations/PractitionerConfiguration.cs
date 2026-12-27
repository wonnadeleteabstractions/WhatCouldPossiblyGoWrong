using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Practitioner"/> for db.
/// </summary>
public sealed class PractitionerConfiguration : IEntityTypeConfiguration<Practitioner>
{
    /// <summary>Name of the shadow foreign key that links employments to their practitioner.</summary>
    public const string ForeignKeyName = "PractitionerId";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Practitioner> builder)
    {
        builder.ToTable("Practitioners");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => PractitionerId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            p => p.UserId);

        builder.ComplexValue(
            p => p.FirstName,
            FirstName.MaxLength);

        builder.ComplexValue(
            p => p.LastName,
            LastName.MaxLength);

        builder.ComplexValue(
            p => p.LicenseNumber,
            LicenseNumber.MaxLength);

        builder.ComplexValue(
            p => p.RegisteredAt);

        builder.Property(p => p.Profession)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.IsActive);

        builder.PrimitiveCollection(p => p.Specialities)
            .HasField("_specialities")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .ElementType(element => element
                .HasConversion(new ValueConverter<Speciality, string>(
                    speciality => speciality.Value,
                    value => Speciality.Of(value)))
                .HasMaxLength(Speciality.MaxLength));

        builder.Ignore(p => p.FullName);

        builder.HasMany(p => p.Employments)
            .WithOne()
            .HasForeignKey(ForeignKeyName)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Navigation(p => p.Employments)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.UseOptimisticConcurrency();

        builder
            .HasIndex(p => p.UserId.Value)
            .IsUnique()
            .HasDatabaseName("UX_Practitioners_UserId");

        builder
            .HasIndex(p => p.LicenseNumber.Value)
            .IsUnique()
            .HasDatabaseName("UX_Practitioners_LicenseNumber");

        builder
            .HasIndex(p => new
            {
                Last = p.LastName.Value,
                First = p.FirstName.Value
            })
            .HasDatabaseName("IX_Practitioners_LastName_FirstName");
    }
}