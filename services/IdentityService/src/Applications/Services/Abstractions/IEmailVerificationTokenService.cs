using WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Emails;

namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Abstractions;

/// <summary>
///     Creates and validates email verification tokens.
/// </summary>
public interface IEmailVerificationTokenService
{
    /// <summary>
    ///     Creates a verification link bound to the user's current email.
    /// </summary>
    EmailVerificationLink CreateLink(
        Guid userId,
        string email,
        DateTimeOffset currentTime);

    /// <summary>
    ///     Reads the user identifier so the caller can load the user. The signature is not validated here.
    /// </summary>
    Guid ReadUserId(string token);

    /// <summary>
    ///     Validates the signature, the binding to the current email and the expiration.
    /// </summary>
    void Validate(
        string token,
        string currentEmail,
        DateTimeOffset currentTime);
}