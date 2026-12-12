namespace WhatCouldPossiblyGoWrong.Shared.HostSide.WebApi.Modules.Authorization;

/// <summary>
///     Configuration options for validating JWT access tokens.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "JwtSettings";

    public required string Issuer { get; init; }

    public required string Audience { get; init; }

    public string? SigningKey { get; init; }

    public string? Authority { get; init; }

    public bool RequireHttpsMetadata { get; init; } = true;

    public TimeSpan ClockSkew { get; init; } = TimeSpan.FromSeconds(30);
}