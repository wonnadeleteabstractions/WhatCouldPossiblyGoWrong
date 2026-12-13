namespace WhatCouldPossiblyGoWrong.IdentityService.Applications.Services.Options;

/// <summary>
///     Keycloak configuration options.
/// </summary>
public sealed class KeycloakOptions
{
    public const string SectionName = "KeycloakSettings";

    public required string AuthServerUrl { get; set; }

    public required string Realm { get; set; }

    public required string Resource { get; set; }

    public required string Secret { get; set; }
}