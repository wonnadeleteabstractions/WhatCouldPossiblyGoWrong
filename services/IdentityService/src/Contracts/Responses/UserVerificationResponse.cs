namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;

/// <summary>
///     Represents a user state change that requires email verification (registration or email change).
/// </summary>
public sealed record UserVerificationResponse(
    UserResponse User,
    string VerificationLink,
    DateTimeOffset VerificationLinkExpiresAt);