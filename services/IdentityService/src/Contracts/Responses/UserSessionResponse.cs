namespace WhatCouldPossiblyGoWrong.IdentityService.Contracts.Responses;

/// <summary>
///     Represents an active user session in Keycloak.
/// </summary>
public sealed record UserSessionResponse(
    string Id,
    string? IpAddress,
    DateTimeOffset StartedAt,
    DateTimeOffset LastAccessAt,
    IReadOnlyCollection<string> Clients,
    bool IsCurrent = false);