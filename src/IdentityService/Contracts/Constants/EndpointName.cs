namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Constants;

/// <summary>
///     Defines identity API endpoint names.
/// </summary>
public static class EndpointName
{
    public const string RegisterUser = nameof(RegisterUser);
    public const string Login = nameof(Login);
    public const string RefreshToken = nameof(RefreshToken);
    public const string ConfirmEmail = nameof(ConfirmEmail);
    public const string GetCurrentUser = nameof(GetCurrentUser);
    public const string GetUserById = nameof(GetUserById);
    public const string ChangeEmail = nameof(ChangeEmail);
    public const string GenerateEmailVerificationLink = nameof(GenerateEmailVerificationLink);
    public const string GetUserSessions = nameof(GetUserSessions);
    public const string GetCurrentSession = nameof(GetCurrentSession);
    public const string TerminateSession = nameof(TerminateSession);
    public const string TerminateOtherSessions = nameof(TerminateOtherSessions);
}
