namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;

/// <summary>
///     Represents an OAuth2/OIDC token pair returned by Keycloak.
/// </summary>
public sealed record TokensPairResponse(
    string AccessToken,
    string RefreshToken,
    long ExpiresIn,
    long RefreshExpiresIn,
    string TokenType);