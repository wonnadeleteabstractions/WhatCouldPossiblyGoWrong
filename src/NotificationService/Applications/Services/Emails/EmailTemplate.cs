namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Emails;

/// <summary>
///     Raw email template with <c>{{Key}}</c> placeholders.
/// </summary>
public sealed record EmailTemplate(
    string Subject,
    string HtmlBody,
    string TextBody);