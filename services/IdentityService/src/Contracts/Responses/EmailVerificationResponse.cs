namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;

/// <summary>
///     Represents generated email verification link details along with recipient info.
/// </summary>
public sealed record EmailVerificationResponse(
    Guid UserId,
    string Email,
    string FirstName,
    string LastName,
    bool IsSubscribedToNotifications,
    string VerificationLink,
    DateTimeOffset ExpiresAt);