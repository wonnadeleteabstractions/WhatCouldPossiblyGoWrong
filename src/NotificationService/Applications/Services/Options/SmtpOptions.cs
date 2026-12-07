using MailKit.Security;

namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Options;

/// <summary>
///     SMTP configuration options.
/// </summary>
public sealed class SmtpOptions
{
    public const string SectionName = "SmtpSettings";

    public string Host { get; set; } = string.Empty;

    public int Port { get; set; } = 587;

    public SecureSocketOptions Security { get; set; } = SecureSocketOptions.StartTls;

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string SenderAddress { get; set; } = string.Empty;

    public string SenderName { get; set; } = string.Empty;

    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}