using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.Entities;
using WhatCouldPossiblyGoWrong.ClinicalService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.ClinicalService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="AccessGrant"/> for db.
/// </summary>
public sealed class AccessGrantConfiguration : IEntityTypeConfiguration<AccessGrant>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<AccessGrant> builder)
    {
        builder.ToTable("AccessGrants");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => AccessGrantId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            g => g.DoctorId);

        builder.OptionalComplexValue(
            g => g.Reason,
            AccessGrantReason.MaxLength);

        builder.ComplexValue(
            g => g.GrantedAt);

        builder.ComplexValue(
            g => g.ExpiresAt);

        builder.OptionalComplexValue(
            g => g.RevokedAt);

        builder.ComplexValue(
            g => g.CreatedAt);

        builder.Property(g => g.Basis)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(g => g.IsRevoked);
    }
}