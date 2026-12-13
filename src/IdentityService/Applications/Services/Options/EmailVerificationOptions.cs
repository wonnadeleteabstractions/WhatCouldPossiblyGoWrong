namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;

/// <summary>
///     Email verification configuration options.
/// </summary>
public sealed class EmailVerificationOptions
{
    public const string SectionName = "EmailVerificationSettings";

    public required string VerificationUrl { get; set; }

    public required string SigningSecret { get; set; }

    public TimeSpan TokenLifetime { get; init; } = TimeSpan.FromHours(24);
}