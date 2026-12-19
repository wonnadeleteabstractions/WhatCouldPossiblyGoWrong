namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Requests;

/// <summary>
///     Request to authenticate a user.
/// </summary>
public sealed record LoginRequest(
    string Email,
    string Password);
