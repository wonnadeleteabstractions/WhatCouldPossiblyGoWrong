namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Emails;

/// <summary>
///     A signed email verification link.
/// </summary>
public sealed record EmailVerificationLink(
    string Link,
    DateTimeOffset ExpiresAt);