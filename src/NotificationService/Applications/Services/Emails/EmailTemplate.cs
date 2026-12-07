namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Templates;

/// <summary>
///     Raw email template with <c>{{Key}}</c> placeholders.
/// </summary>
public sealed record EmailTemplate(
    string Subject,
    string HtmlBody,
    string TextBody);