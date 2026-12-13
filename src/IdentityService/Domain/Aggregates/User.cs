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

    /// <summary>User's phone number.</summary>
    public PhoneNumber PhoneNumber { get; private set; }

    /// <summary>Indicates whether the user's phone number has been confirmed.</summary>
    public bool IsPhoneNumberConfirmed { get; private set; }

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

    /// <summary>Date and time when the user was last active (UTC).</summary>
    public UtcTimestamp LastSeenAt { get; private set; }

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
        PhoneNumber phoneNumber,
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
        PhoneNumber = phoneNumber;
        IsPhoneNumberConfirmed = false;
        FirstName = firstName;
        LastName = lastName;
        Sex = sex;
        BirthDate = birthDate;
        CreatedAt = createdAt;
        LastSeenAt = createdAt;
        Role = role;
        IsSubscribedToNotifications = isSubscribedToNotifications;
    }

    /// <summary>
    ///     Creates a new user.
    /// </summary>
    public static User Create(
        Guid id,
        string email,
        string phoneNumber,
        string firstName,
        string lastName,
        string sex,
        DateOnly birthDate,
        DateTimeOffset createdAt,
        UserRole role = UserRole.Client,
        bool isSubscribedToNotifications = true)
    {
        var resolvedRole = ToRoleType(role);
        var createdTimestamp = UtcTimestamp.Of(createdAt);

        return new User(
            UserId.Of(id),
            Email.Of(email),
            PhoneNumber.Of(phoneNumber),
            FirstName.Of(firstName),
            LastName.Of(lastName),
            Sex.Of(sex),
            BirthDate.Of(birthDate),
            createdTimestamp,
            resolvedRole,
            isSubscribedToNotifications);
    }

    /// <summary>
    ///     Updates the user's email address and resets its confirmation status.
    /// </summary>
    public void ChangeEmail(string email)
    {
        var updatedEmail = Email.Of(email);

        if (Email == updatedEmail)
        {
            return;
        }

        Email = updatedEmail;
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
    ///     Updates the user's phone number and resets its confirmation status.
    /// </summary>
    public void ChangePhoneNumber(string phoneNumber)
    {
        var updatedPhoneNumber = PhoneNumber.Of(phoneNumber);

        if (PhoneNumber == updatedPhoneNumber)
        {
            return;
        }

        PhoneNumber = updatedPhoneNumber;
        IsPhoneNumberConfirmed = false;
    }

    /// <summary>
    ///     Marks the user's phone number as confirmed.
    /// </summary>
    public void ConfirmPhoneNumber()
    {
        if (IsPhoneNumberConfirmed)
        {
            return;
        }

        IsPhoneNumberConfirmed = true;
    }

    /// <summary>
    ///     Updates the user's personal profile details.
    /// </summary>
    public void UpdateProfile(
        string firstName,
        string lastName,
        string sex,
        DateOnly birthDate)
    {
        FirstName = FirstName.Of(firstName);
        LastName = LastName.Of(lastName);
        Sex = Sex.Of(sex);
        BirthDate = BirthDate.Of(birthDate);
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
    ///     Updates the timestamp of the user's last recorded activity.
    /// </summary>
    public void UpdateLastSeen(DateTimeOffset seenAt)
    {
        var timestamp = UtcTimestamp.Of(seenAt);

        if (timestamp < CreatedAt)
        {
            throw new IdentityException(
                "The last seen time cannot be earlier than the time the user was created.");
        }

        if (timestamp <= LastSeenAt)
        {
            return;
        }

        LastSeenAt = timestamp;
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