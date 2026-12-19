namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;

/// <summary>
///     Request to renew the access and refresh tokens.
/// </summary>
public sealed record RefreshTokenRequest(string RefreshToken);
