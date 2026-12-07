namespace WhatCouldPossiblyGoWrong.NotificationService.Applications.Services.Templates;

/// <summary>
///     Email content with every placeholder substituted.
/// </summary>
public sealed record RenderedEmail(
    string Subject,
    string HtmlBody,
    string TextBody);