using WhatCouldPossiblyGoWrong.IdentityService.Domain.Exceptions;
using WhatCouldPossiblyGoWrong.IdentityService.Domain.ValueObjects;
using WhatCouldPossiblyGoWrong.Shared.Common.Authorization;

namespace WhatCouldPossiblyGoWrong.IdentityService.Domain.Aggregates;

/// <summary>
///     Represents a user aggregate.
/// </summary>
public sealed class User
{
    /// <summary>Unique identifier of the user.</summary>
    public UserId Id { get; }

    /// <summary>User's email address.</summary>
    public Email Email { get; private set; }

    /// <summary>Indicates whether the user's email address has been confirmed.</summary>
    public bool IsEmailConfirmed { get; private set; }

    /// <summary>Authorization role assigned to the user.</summary>
    public UserRoleTypes Role { get; private set; } = UserRoleTypes.Client;

    /// <summary>User's first name.</summary>
    public FirstName FirstName { get; private set; }

    /// <summary>User's last name.</summary>
    public LastName LastName { get; private set; }

    /// <summary>User's biological sex.</summary>
    public Sex Sex { get; private set; }

    /// <summary>Indicates whether the user is subscribed to notifications.</summary>
    public bool IsSubscribedToNotifications { get; private set; } = true;

    /// <summary>User's date of birth.</summary>
    public BirthDate BirthDate { get; private set; }

    /// <summary>Date and time when the user account was created (UTC).</summary>
    public UtcTimestamp CreatedAt { get; }

    /// <summary>
    ///     Private constructor for EF Core.
    /// </summary>
    private User()
    {
    }

    /// <summary>
    ///     Private constructor used by the factory method.
    /// </summary>
    private User(
        UserId id,
        Email email,
        FirstName firstName,
        LastName lastName,
        Sex sex,
        BirthDate birthDate,
        UtcTimestamp createdAt,
        UserRoleTypes role,
        bool isSubscribedToNotifications)
    {
        Id = id;
        Email = email;
        IsEmailConfirmed = false;
        FirstName = firstName;
        LastName = lastName;
        Sex = sex;
        BirthDate = birthDate;
        CreatedAt = createdAt;
        Role = role;
        IsSubscribedToNotifications = isSubscribedToNotifications;
    }

    /// <summary>
    ///     Creates a new user.
    /// </summary>
    public static User Create(
        UserId id,
        Email email,
        FirstName firstName,
        LastName lastName,
        Sex sex,
        BirthDate birthDate,
        UtcTimestamp createdAt,
        UserRole role = UserRole.Client,
        bool isSubscribedToNotifications = true)
    {
        var resolvedRole = ToRoleType(role);

        return new User(
            id,
            email,
            firstName,
            lastName,
            sex,
            birthDate,
            createdAt,
            resolvedRole,
            isSubscribedToNotifications);
    }

    /// <summary>
    ///     Updates the user's email address and resets its confirmation status.
    /// </summary>
    public void ChangeEmail(Email email)
    {
        if (Email == email)
        {
            return;
        }

        Email = email;
        IsEmailConfirmed = false;
    }

    /// <summary>
    ///     Marks the user's email address as confirmed.
    /// </summary>
    public void ConfirmEmail()
    {
        if (IsEmailConfirmed)
        {
            return;
        }

        IsEmailConfirmed = true;
    }

    /// <summary>
    ///     Updates the user's personal profile details.
    /// </summary>
    public void UpdateProfile(
        FirstName firstName,
        LastName lastName,
        Sex sex,
        BirthDate birthDate)
    {
        FirstName = firstName;
        LastName = lastName;
        Sex = sex;
        BirthDate = birthDate;
    }

    /// <summary>
    ///     Updates the user's authorization role using a <see cref="UserRole" /> value.
    /// </summary>
    public void ChangeRole(UserRole role)
    {
        var resolvedRole = ToRoleType(role);

        if (string.Equals(Role?.Id, resolvedRole.Id, StringComparison.Ordinal))
        {
            return;
        }

        Role = resolvedRole;
    }

    /// <summary>
    ///     Updates the user's authorization role using a <see cref="UserRoleTypes" /> definition.
    /// </summary>
    public void ChangeRole(UserRoleTypes role)
    {
        if (role is null || string.IsNullOrWhiteSpace(role.Id))
        {
            throw new IdentityException("User role cannot be empty.");
        }

        if (!Enum.TryParse<UserRole>(role.Id, ignoreCase: false, out var parsedRole) ||
            !Enum.IsDefined(parsedRole) ||
            !string.Equals(parsedRole.ToString(), role.Id, StringComparison.Ordinal))
        {
            throw new IdentityException($"The specified user role '{role.Id}' is invalid.");
        }

        ChangeRole(parsedRole);
    }

    /// <summary>
    ///     Checks whether the user is assigned the specified role.
    /// </summary>
    public bool HasRole(UserRole role) =>
        Enum.IsDefined(role) && string.Equals(Role?.Id, role.ToString(), StringComparison.Ordinal);

    /// <summary>
    ///     Subscribes the user to notifications.
    /// </summary>
    public void SubscribeToNotifications()
    {
        if (IsSubscribedToNotifications)
        {
            return;
        }

        IsSubscribedToNotifications = true;
    }

    /// <summary>
    ///     Unsubscribes the user from notifications.
    /// </summary>
    public void UnsubscribeFromNotifications()
    {
        if (!IsSubscribedToNotifications)
        {
            return;
        }

        IsSubscribedToNotifications = false;
    }

    /// <summary>
    ///     Calculates the user's age in full years as of the specified date.
    /// </summary>
    public int GetAge(DateOnly asOfDate) => BirthDate.GetAge(asOfDate);

    private static UserRoleTypes ToRoleType(UserRole role)
    {
        if (!Enum.IsDefined(role))
        {
            throw new IdentityException("The specified user role is invalid.");
        }

        return role switch
        {
            UserRole.PlatformAdministrator => UserRoleTypes.PlatformAdministrator,
            UserRole.PlatformSupport => UserRoleTypes.PlatformSupport,
            UserRole.TenantOwner => UserRoleTypes.TenantOwner,
            UserRole.TenantAdministrator => UserRoleTypes.TenantAdministrator,
            UserRole.TenantManager => UserRoleTypes.TenantManager,
            UserRole.StaffMember => UserRoleTypes.StaffMember,
            UserRole.Client => UserRoleTypes.Client,
            _ => throw new IdentityException("The specified user role is invalid.")
        };
    }
}