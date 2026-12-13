namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;

/// <summary>
///     Represents user profile and notification preference data.
/// </summary>
public sealed record UserResponse(
    Guid Id,
    string Email,
    bool IsEmailConfirmed,
    string PhoneNumber,
    bool IsPhoneNumberConfirmed,
    string Role,
    string FirstName,
    string LastName,
    string Sex,
    bool IsSubscribedToNotifications,
    DateOnly BirthDate,
    DateTimeOffset CreatedAt);