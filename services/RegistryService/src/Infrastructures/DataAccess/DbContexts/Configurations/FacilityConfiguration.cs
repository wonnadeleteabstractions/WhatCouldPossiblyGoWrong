using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.RegistryService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.RegistryService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="Facility"/> for db.
/// </summary>
public sealed class FacilityConfiguration : IEntityTypeConfiguration<Facility>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.ToTable("Facilities");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => FacilityId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            f => f.Name,
            FacilityName.MaxLength);

        builder.ComplexValue(
            f => f.LicenseNumber,
            LicenseNumber.MaxLength);

        builder.ComplexValue(
            f => f.PhoneNumber,
            PhoneNumber.MaxLength);

        builder.OptionalComplexValue(
            f => f.Email,
            Email.MaxLength);

        builder.ComplexValue(
            f => f.RegisteredAt);

        builder.OptionalComplexValue(
            f => f.ClosedAt);

        builder.ComplexProperty(f => f.Address, address =>
        {
            address.Property(a => a.Region)
                .HasColumnName("AddressRegion")
                .HasMaxLength(Address.MaxRegionLength);

            address.Property(a => a.City)
                .HasColumnName("AddressCity")
                .HasMaxLength(Address.MaxCityLength);

            address.Property(a => a.Street)
                .HasColumnName("AddressStreet")
                .HasMaxLength(Address.MaxStreetLength);

            address.Property(a => a.Building)
                .HasColumnName("AddressBuilding")
                .HasMaxLength(Address.MaxBuildingLength);

            address.Property(a => a.Room)
                .HasColumnName("AddressRoom")
                .HasMaxLength(Address.MaxRoomLength);

            address.Property(a => a.PostalCode)
                .HasColumnName("AddressPostalCode")
                .HasMaxLength(Address.MaxPostalCodeLength);
        });

        builder.Property(f => f.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(f => f.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(f => f.IsOperating);

        builder.UseOptimisticConcurrency();

        builder
            .HasIndex(f => f.LicenseNumber.Value)
            .IsUnique()
            .HasDatabaseName("UX_Facilities_LicenseNumber");

        builder
            .HasIndex(f => f.Name.Value)
            .HasDatabaseName("IX_Facilities_Name");
    }
}