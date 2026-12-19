namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;

/// <summary>
///     Represents authentication tokens paired with user profile and notification preferences.
/// </summary>
public sealed record AuthResponse(
    TokensPairResponse Tokens,
    UserResponse? User);