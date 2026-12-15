namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;

/// <summary>
///     Request to register a new user.
/// </summary>
public sealed record RegisterUserRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Sex,
    DateOnly BirthDate,
    bool IsSubscribedToNotifications = true);
