namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;

/// <summary>
///     Email branding configuration options.
/// </summary>
public sealed class EmailBrandingOptions
{
    public const string SectionName = "EmailBrandingSettings";

    public string AppName { get; set; } = "WCPGW";

    public string SecureAccountUrl { get; set; } = string.Empty;
}