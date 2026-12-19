using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WhatCouldPossiblyGoWrong.IdentityService.Domain.Aggregates;
using WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;
using WhatCouldPossiblyGoWrong.Shared.Postgres.Extensions;

namespace WhatCouldPossiblyGoWrong.IdentityService.Infrastructures.DataAccess.DbContexts.Configurations;

/// <summary>
///     Configures <see cref="User"/> for db.
/// </summary>
public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    private const int RoleMaxLength = 50;

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .HasColumnName("Id")
            .HasConversion(id => id.Value, value => UserId.Of(value))
            .ValueGeneratedNever();

        builder.ComplexValue(
            u => u.Email,
            Email.MaxLength);

        builder.ComplexValue(
            u => u.FirstName,
            FirstName.MaxLength);

        builder.ComplexValue(
            u => u.LastName,
            LastName.MaxLength);

        builder.ComplexValue(
            u => u.Sex,
            maxLength: 20);

        builder.ComplexValue(
            u => u.BirthDate);

        builder.ComplexValue(
            u => u.CreatedAt);

        builder.Property(u => u.IsEmailConfirmed);

        builder.Property(u => u.IsSubscribedToNotifications);

        // The role is stored by its Keycloak role name and resolved back to the well-known definition.
        builder.Property(u => u.Role)
            .HasConversion(
                role => role.Id!,
                id => ToRoleType(id),
                new ValueComparer<UserRoleTypes>(
                    (left, right) => left!.Id == right!.Id,
                    role => role.Id!.GetHashCode(StringComparison.Ordinal),
                    role => ToRoleType(role.Id!)))
            .HasMaxLength(RoleMaxLength)
            .IsRequired();

        builder
            .HasIndex(u => new { Email = u.Email.Value })
            .IsUnique()
            .HasDatabaseName("UX_Users_Email");
    }

    private static UserRoleTypes ToRoleType(string id) =>
        Enum.TryParse<UserRole>(id, ignoreCase: false, out var role)
            ? UserRoleMapper.ToDefinition(role)
            : new UserRoleTypes { Id = id, Name = id };
}
